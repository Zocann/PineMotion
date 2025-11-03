using PinyaProject.Models.Enums;

namespace PinyaProject.Services;

public static class ErrorHandlerService
{
    public static string ErrorMessage(ServiceResultError error)
    {
        return error switch
        {
            ServiceResultError.NoError => "Žádná zpráva",
            ServiceResultError.NotFound => "Požadovaná entita neexistuje",
            ServiceResultError.ServerError => "Chyba serveru.",
            ServiceResultError.DuplicitId => "Chyba databáze.",
            _ => "Neznámá chybová zpráva"
        };
    }
}