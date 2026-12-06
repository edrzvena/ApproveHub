namespace ApproveHub.Core.Exceptions;

public class NotFoundException(string entityName, object key)
    : Exception($"{entityName} dengan id {key} tidak ditemukan.");