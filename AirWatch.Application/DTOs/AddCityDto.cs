using System.ComponentModel.DataAnnotations;

namespace AirWatch.Application.DTOs;

public record AddCityDto(
    [Required, StringLength(100)] string City,
    [Required, StringLength(100)] string State,
    [Required, StringLength(100)] string Country);
