namespace Tark.Application.UseCases.Setup;

public sealed class SetupAlreadyCompletedException()
    : InvalidOperationException("Setup has already been completed.");
