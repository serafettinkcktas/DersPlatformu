using Application.Feature.Command.User.CreateAdmin;
using MediatR;

namespace Api;

public static class FirstAdminExtensions
{
    // hic yonetici yoksa IlkYonetici ayarlarindan bir tane olusturulur
    public static async Task CreateFirstAdminAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        try
        {
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var response = await sender.Send(new CreateAdminRequest
            {
                Ad = app.Configuration["IlkYonetici:Ad"],
                Soyad = app.Configuration["IlkYonetici:Soyad"],
                Eposta = app.Configuration["IlkYonetici:Eposta"],
                Parola = app.Configuration["IlkYonetici:Parola"]
            });
            if (response.Olusturuldu)
                app.Logger.LogInformation("İlk yönetici oluşturuldu.");
        }
        catch (Exception exception)
        {
            // veritabani kapali ya da migration eksik olsa da uygulama yine acilsin
            app.Logger.LogError(exception, "İlk yönetici oluşturulamadı.");
        }
    }
}
