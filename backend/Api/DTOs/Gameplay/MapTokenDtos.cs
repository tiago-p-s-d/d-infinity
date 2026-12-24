namespace Api.DTOs.Gameplay;

public record MoveTokenDto(
    int TokenId,
    double CoordX,
    double CoordY
);

public record TokenPositionDto(
    int TokenId,
    double CoordX,
    double CoordY
);

public record EndSessionRequestDto(
    int MapId,
    List<TokenPositionDto> Tokens
);

/// <summary>Figura de régua compartilhada com a sala (coordenadas em pixels da imagem do mapa).</summary>
public record MeasureDto(
    string Mode,
    double X1,
    double Y1,
    double X2,
    double Y2
);
