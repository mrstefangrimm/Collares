
// Stefan Grimm, 2022
// Released to public domain
// Please do not use this as a template for your Web service. This is example code to illustrate Collares.

namespace Collares.WebApiExample {
  public class Program {
    public static void Main(string[] args) {
      CreateHostBuilder(args).Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
            .ConfigureWebHostDefaults(webBuilder => {
              webBuilder.UseStartup<Startup>();
            });
  }
}
