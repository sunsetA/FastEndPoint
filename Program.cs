using FastEndpoints;
using MyWebApp;
using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using static MyWebApp.Users.User;

var bld = WebApplication.CreateBuilder();
bld.Services.AddFastEndpoints();
// 2. 注册AppDbContext（核心：添加数据库上下文服务）
bld.Services.AddDbContext<AppDBContext>();
var app = bld.Build();
app.UseFastEndpoints();

// 新增：手动测试数据库连接
using (var scope = app.Services.CreateScope())
{
    //var data = new UserInfo();
    //data.Id= "123456";
    //data.Name = "测试用户";
    //data.PhoneNumber = "1234567890";
    //data.CreatTime= DateTime.Now;
    //data.Role = 2;
    //data.Email = "89648";
    //data.Password = "123456";
    ////gpt反序列化data为字符串
    //var jsonData = System.Text.Json.JsonSerializer.Serialize(data, new JsonSerializerOptions
    //{
    //    WriteIndented = true,
    //    Converters = { new JsonStringEnumConverter() }
    //});
    //Console.WriteLine(jsonData);
//    {
//        "Id": "123456",
//  "Name": "huafeng",
//  "PhoneNumber": "1234567890",
//  "Password": "123456",
//  "Email": "89648",
//  "Role": 2,
//  "CreatTime": "2026-03-16T16:17:49.6485464+08:00"
//}

    var dbContext = scope.ServiceProvider.GetRequiredService<AppDBContext>();
    try
    {
        // 尝试连接数据库，并执行一个简单的查询（不修改数据）
        var canConnect = await dbContext.Database.CanConnectAsync();
        if (canConnect)
        {
            Console.WriteLine(" 数据库连接成功！");
        }
        else
        {
            Console.WriteLine(" 数据库连接失败！");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($" 数据库连接异常：{ex.Message}");
    }
}

app.Run();
