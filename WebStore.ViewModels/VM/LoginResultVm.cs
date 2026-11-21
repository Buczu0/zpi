namespace WebStore.ViewModels.VM;

// Nazwy są częścią kontraktu ćwiczenia, niezależną od ustawień serializatora.
public sealed record LoginResultVm(string access_token, string expires_in);
