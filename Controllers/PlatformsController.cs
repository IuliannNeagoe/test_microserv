using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PlatformService.Data.Repo.Interfaces;
using PlatformService.DTOs;
using PlatformService.Models;

namespace PlatformService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PlatformsController : ControllerBase
{
    private readonly IPlatformRepository _repository;
    private readonly IMapper _mapper;

    public PlatformsController(IPlatformRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PlatformReadDto>>> GetAll()
    {
        var platforms = await _repository.GetAllAsync();

        if (platforms.Any())
        {
            var platformDtos = _mapper.Map<IEnumerable<PlatformReadDto>>(platforms);
            return Ok(platformDtos);
        }

        return NotFound();
    }

    [HttpGet("{id}", Name ="GetById")]
    public async Task<ActionResult<PlatformReadDto>> Get(int id)
    {
        var platform = await _repository.GetByIdAsync(id);

        if (platform != null)
        {
            var platformDto = _mapper.Map<PlatformReadDto>(platform);
            return Ok(platformDto);
        }

        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<PlatformReadDto>> Create([FromBody]PlatformCreateDto platformCreateDto)
    {
        if (platformCreateDto != null)
        {
            var platform = _mapper.Map<Platform>(platformCreateDto);
            await _repository.CreatePlatformAsync(platform);
            await _repository.SaveChangesAsync();

            var platformDto = _mapper.Map<PlatformReadDto>(platform);
            return CreatedAtRoute("GetById", new { id = platformDto.Id }, platformDto);
        }

        return NotFound();
    }
}