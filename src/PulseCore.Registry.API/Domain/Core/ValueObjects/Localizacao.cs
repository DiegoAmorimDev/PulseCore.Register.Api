namespace Domain.Core.ValueObjects;

public record Localizacao
{
    public double Latitude { get; init; }
    public double Longitude { get; init; }

    public Localizacao(double latitude, double longitude)
    {
        if (latitude < -90 || latitude > 90)
            throw new ArgumentException("A latitude deve estar entre -90 e 90 graus.");

        if (longitude < -180 || longitude > 180)
            throw new ArgumentException("A longitude deve estar entre -180 e 180 graus.");

        Latitude = latitude;
        Longitude = longitude;
    }
}