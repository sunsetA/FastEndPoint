using FastEndpoints;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebApp.Users
{
    public class User
    {

        /// <summary>
        /// 用户信息类，包含用户的基本信息，如ID、电话号码、密码、姓名、邮箱、角色和创建时间等。
        /// </summary>
        [Table("t_user")]
        public class UserInfo
        {
            [Column("id")]
            public string Id { get; set; }
            [Column("name")]
            public string Name { get; set; }
            [Column("phonenumber")]
            public string PhoneNumber { get; set; }
            [Column("password")]
            public string Password { get; set; }
            [Column("email")]
            public string Email { get; set; }
            [Column("role")]
            public int Role { get; set; } = 0;
            [Column("creattime")]

            public DateTime CreatTime { get; set; } = DateTime.Now;
        }

        /// <summary>
        /// 用户登录信息类，包含用户登录所需的基本信息，如电话号码和密码等。
        /// </summary>
        public class UserLoginInfo
        {
            public string PhoneNumber { get; set; }
            public string Password { get; set; }

        }

        public class UserDeleteInfo 
        {
            public string PhoneNumber { get; set; }
        }



        public class UserEndPoint : Endpoint<UserLoginInfo, UserInfo>
        {
            private readonly AppDBContext _dbContext;

            public UserEndPoint(AppDBContext dbContext)
            {
                _dbContext = dbContext;
            }
            public override void Configure()
            {
                Post("/api/user/Login");
                AllowAnonymous();
            }
            public override async Task HandleAsync(UserLoginInfo req, CancellationToken ct)
            {
                //校验用户输入的电话号码和密码是否正确，然后返回完整的用户信息给前端。
                var user = await _dbContext.Users.FirstOrDefaultAsync(
                    u => u.PhoneNumber == req.PhoneNumber &&
                    u.Password == req.Password, ct);
                if (user == null)
                {
                    //await SendNotFoundAsync(ct);
                    //gpt 这里如果直接返回 NotFoundAsync，前端可能无法区分是电话号码不存在还是密码错误。可以考虑返回一个统一的错误消息，避免泄露过多信息。
                    // 返回统一的错误消息，避免泄露具体是电话号码不存在还是密码错误
                    //await Send.BadRequestAsync("Invalid phone number or password.", ct);
                    await HttpContext.Response.WriteAsJsonAsync(new { code = "4300", message = "电话号码或密码错误" }, ct);
                        return;
                    //
                    await Send.NotFoundAsync(ct);
                    return;
                }

                // 不要直接返回包含密码的实体，映射到 DTO（例如 UserInfo）后再返回
                var resp = new UserInfo
                {
                    Id = user.Id,
                    Name = user.Name,
                    PhoneNumber = user.PhoneNumber,
                    Email = user.Email,
                    Role = user.Role,
                    CreatTime = user.CreatTime
                };

                await Send.OkAsync(resp, ct);
            }


            public void Login(UserLoginInfo userLoginInfo)
            {

            }

        }

        public class RigistUser : Endpoint<UserInfo>
        {

            private readonly AppDBContext _dbContext;
            public RigistUser(AppDBContext dbContext)
            {
                _dbContext = dbContext;
            }
            public override void Configure()
            {
                Post("/api/user/Rigist");
                AllowAnonymous();
            }
            public override async Task HandleAsync(UserInfo req, CancellationToken ct)
            {
                var existingUser = await _dbContext.Users.FirstOrDefaultAsync(
                    u => u.PhoneNumber == req.PhoneNumber, ct);

                if (existingUser != null)
                {
                    HttpContext.Response.StatusCode = Microsoft.AspNetCore.Http.StatusCodes.Status400BadRequest;
                    await HttpContext.Response.WriteAsJsonAsync(new { code = "4399", message = "电话号码已存在" }, ct);
                    return;
                }

                //校验用户输入的电话号码和密码是否正确，然后返回完整的用户信息给前端。
                await _dbContext.Users.AddAsync(req, ct);
                await _dbContext.SaveChangesAsync(ct);
                await Send.OkAsync(req, ct);
            }
        }

        public class DeleteUser : Endpoint<UserDeleteInfo>
        {
            private readonly AppDBContext _dbContext;
            public DeleteUser(AppDBContext dbContext)
            {
                _dbContext = dbContext;
            }
            public override void Configure()
            {
                Post("/api/user/Delete");
                AllowAnonymous();
            }
            public override async Task HandleAsync(UserDeleteInfo req, CancellationToken ct)
            {
                var user = await _dbContext.Users.FirstOrDefaultAsync(
                    u => u.PhoneNumber == req.PhoneNumber , ct);
                if (user == null)
                {
                    await HttpContext.Response.WriteAsJsonAsync(new { code = "4300", message = "电话号码不存在" }, ct);
                    return;
                }
                _dbContext.Users.Remove(user);
                await _dbContext.SaveChangesAsync(ct);
                await Send.OkAsync(ct);
            }
        }
    }
}

