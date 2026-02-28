using Base.API.DTOs;
using Base.DAL.Models.SystemModels;
using Base.Repo.Implementations;
using Base.Repo.Interfaces;
using Microsoft.AspNetCore.Mvc;
using RepositoryProject.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Base.API.Controllers
{
    [Route("api/[controller]")]

    public class SchoolsController : ControllerBase
    {
        private readonly IUnitOfWork unitOfWork;

        public SchoolsController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }
        /// <summary>
        /// Register a new school
        /// </summary>
        /// <param name="schoolDTO"></param>
        /// <returns></returns>
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody]CreateSchoolRequestDTO schoolDTO)
        {
            School school = new School
            {
                Name = schoolDTO.Name,
                Email = schoolDTO.Email,
                AddressCountry = schoolDTO.AddressCountry,
                AddressGovernRate = schoolDTO.AddressGovernRate,
                AddressCity = schoolDTO.AddressCity,
                AddressLocation = schoolDTO.AddressLocation,
                Phone = schoolDTO.Phone,
            };

            await unitOfWork.Repository<School>().AddAsync(school);
            await unitOfWork.CompleteAsync();
            return Ok(new { Message = "School registered successfully" });
        }

        
    }
}
