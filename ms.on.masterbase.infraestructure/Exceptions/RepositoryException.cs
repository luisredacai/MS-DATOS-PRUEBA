using System;

namespace Infrastructure.Exceptions;

/// <summary>
/// Excepción específica para errores en los repositorios
/// </summary>
public class RepositoryException : Exception
{
    /// <summary>
    /// Inicializa una nueva instancia de RepositoryException
    /// </summary>
    public RepositoryException() { }

    /// <summary>
    /// Inicializa una nueva instancia de RepositoryException con un mensaje
    /// </summary>
    /// <param name="message">Mensaje de error</param>
    public RepositoryException(string message) : base(message) { }

    /// <summary>
    /// Inicializa una nueva instancia de RepositoryException con un mensaje y una excepción interna
    /// </summary>
    /// <param name="message">Mensaje de error</param>
    /// <param name="inner">Excepción interna</param>
    public RepositoryException(string message, Exception inner) : base(message, inner) { }
}