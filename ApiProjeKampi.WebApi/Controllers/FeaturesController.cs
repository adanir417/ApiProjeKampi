using ApiProjeKampi.WebApi.Context;
using ApiProjeKampi.WebApi.Dtos.FeatureDtos;
using ApiProjeKampi.WebApi.Entities;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiProjeKampi.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FeaturesController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ApiContext _context;

        public FeaturesController(IMapper mapper, ApiContext context)
        {
            _mapper = mapper;
            _context = context;
        }

        [HttpGet]
        public IActionResult FeatureList()
        {
            var values = _context.Features.ToList();
            return Ok(_mapper.Map<List<ResultFeatureDto>>(values));
        }

        [HttpPost]
        public IActionResult CreateFeature(CreateFeatureDto createFeatureDto)
        {
            var value = _mapper.Map<Feature>(createFeatureDto);
            value.IsActive = false;
            _context.Features.Add(value);
            _context.SaveChanges();
            return Ok("Ekleme islemi basarili");
        }



        [HttpPut]
        public IActionResult UpdateFeature(UpdateFeatureDto updateFeatureDto)
        {
            var featureList = _context.Features.ToList();

            var featureListActiveNumber = featureList.Where(x => x.IsActive).ToList().Count;

            if (featureListActiveNumber == 1)
            {
                var featureCheck = featureList.Where(x => x.IsActive).FirstOrDefault();
                if (featureCheck.FeatureId == updateFeatureDto.FeatureId)
                {

                    return BadRequest("Must at least one feature active");
                }
            }


            foreach (var featureObj in featureList)
            {
                featureObj.IsActive = false;
                _context.Features.Update(featureObj);
                _context.SaveChanges();
                _context.Features.Entry(featureObj).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }
            var feature = _mapper.Map<Feature>(updateFeatureDto);
            _context.Features.Update(feature);
            _context.SaveChanges();
            return Ok("Guncelleme islemi basarili");
        }



        [HttpDelete]
        public IActionResult DeleteFeature(int id)
        {
            var value = _context.Features.Find(id);
            _context.Features.Remove(value);
            _context.SaveChanges();
            _context.Features.Entry(value).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            var featureList = _context.Features.ToList();
            if (featureList.Count == 1)
            {
                featureList[0].IsActive = true;
                _context.Features.Update(featureList[0]);
                _context.SaveChanges();
                _context.Features.Entry(featureList[0]).State = Microsoft.EntityFrameworkCore.EntityState.Detached;

            }
            else if (featureList.Count > 1 && !featureList.Exists(x => x.IsActive))
            {
                featureList[0].IsActive = true;
                _context.Features.Update(featureList[0]);
                _context.SaveChanges();
                _context.Features.Entry(featureList[0]).State = Microsoft.EntityFrameworkCore.EntityState.Detached;
            }
            return Ok("Silme islemi basarili");
        }

        [HttpGet("GetFeature")]
        public IActionResult GetFeature(int id)
        {
            return Ok(_mapper.Map<GetByIdFeatureDto>(_context.Features.Find(id)));
        }
    }
}
