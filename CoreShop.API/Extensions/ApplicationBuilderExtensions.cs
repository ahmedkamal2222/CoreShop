using CoreShop.API.Middleware;

namespace CoreShop.API.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static WebApplication ConfigureMiddleware(this WebApplication app)
        {
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //using var scope = app.Services.CreateScope();

                //var initializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>();

                //await initializer.InitializeAsync();

                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseMiddleware<ExceptionMiddleware>();

            app.UseStatusCodePagesWithReExecute("/errors/{0}");

            app.UseHttpsRedirection();

            app.UseAuthentication();

            app.UseAuthorization();

            app.UseStaticFiles();

            app.MapControllers();

            return app;
        }
    }
}
