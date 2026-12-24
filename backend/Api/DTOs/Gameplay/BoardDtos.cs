using System.ComponentModel.DataAnnotations;

namespace Api.DTOs.Gameplay;

public record MapObstacleDto(int Id, string Kind, double X1, double Y1, double X2, double Y2, bool BlocksVision);

public record GridStateDto(int CellSize, int OffsetX, int OffsetY, double ScalePerCell, string ScaleUnit);

/// <summary>Estado completo do tabuleiro do mapa ativo: fog, objetos que bloqueiam visão e calibragem do grid.</summary>
public record FogStateDto(bool Enabled, double VisionRadius, int? MapId, List<MapObstacleDto> Obstacles, GridStateDto? Grid);

public record FogSettingsRequest(bool Enabled, [Range(0.5, 100)] double VisionRadius);

public record CreateObstacleRequest(
    [Required] string Kind,
    double X1, double Y1, double X2, double Y2,
    bool BlocksVision = true);

public record UpdateObstacleRequest(string? Kind, bool? BlocksVision);

public record GridSettingsRequest(
    [Range(10, 400)] int CellSize,
    [Range(-400, 400)] int OffsetX,
    [Range(-400, 400)] int OffsetY,
    [Range(0.01, 100000)] double ScalePerCell = 1.5,
    [Required, MaxLength(8)] string ScaleUnit = "m");
