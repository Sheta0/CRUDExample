using CRUDExample.Filters;
using CRUDExample.Filters.ActionFilters;
using CRUDExample.Filters.AuthorizationFilters;
using CRUDExample.Filters.ExceptionFilters;
using CRUDExample.Filters.ResourceFilter;
using CRUDExample.Filters.ResultFilters;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;

namespace CRUDExample.Controllers
{
    [Route("[controller]")]
    [ResponseHeaderFilterFactory("X-Custom-Key-PersonsController", "Custom-Value-PersonsController", 3)]
    [TypeFilter(typeof(HandleExceptionFilter))]
    [TypeFilter(typeof(PersonsAlwaysRunResultFilter))]
    public class PersonsController(IPersonsService personsService, ICountriesService countriesService, ILogger<PersonsController> logger) : Controller
    {
        [Route("[action]")]
        [Route("/")]
        [ServiceFilter(typeof(PersonsListActionFilter), Order = 4)]
        [ResponseHeaderFilterFactory("X-Custom-Key-Index", "Custom-Value-Index", 1)]
        [TypeFilter(typeof(PersonsListResultFilter))]
        [SkipFilter]
        public async Task<IActionResult> Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
        {
            logger.LogInformation("Index action method of PersonsController called");
            logger.LogDebug("SearchBy: {SearchBy} SearchString: {SearchString} SortBy: {SortBy} SortOrder: {SortOrder}", searchBy, searchString, sortBy, sortOrder);

            //ViewBag.SearchFields = new Dictionary<string, string>()
            //{
            //    { nameof(PersonResponse.PersonName), "Person Name" },
            //    { nameof(PersonResponse.Email), "Email"  },
            //    { nameof(PersonResponse.DateOfBirth), "Date Of Birth"   },
            //    { nameof(PersonResponse.Gender), "Gender"   },
            //    { nameof(PersonResponse.Country), "Country"   },
            //    { nameof(PersonResponse.Address), "Address"  },
            //};

            List<PersonResponse> allPersons = await personsService.GetFilteredPersons(searchBy, searchString);
            //ViewBag.CurrentSearchBy = searchBy;
            //ViewBag.CurrentSearchString = searchString;

            List<PersonResponse> sortedPersons = await personsService.GetSortedPersons(allPersons, sortBy, sortOrder);
            //ViewBag.CurrentSortBy = sortBy;
            //ViewBag.CurrentSortOrder = sortOrder;

            return View(sortedPersons);
        }

        [HttpGet]
        [Route("[action]")]
        [ResponseHeaderFilterFactory("X-Custom-Key-Create", "Custom-Value-Create", 4)]
        public async Task<IActionResult> Create()
        {
            var countries = await countriesService.GetAllCountries();
            ViewBag.Countries = countries.Select(country =>
                new SelectListItem
                {
                    Text = country.CountryName,
                    Value = country.CountryID.ToString()
                }
            );

            return View();
        }

        [HttpPost]
        [Route("[action]")]
        [TypeFilter(typeof(FeatureDisabledResourceFilter))]
        [TypeFilter(typeof(PersonCreateAndUpdatePostActionFilter))]
        public async Task<IActionResult> Create(PersonAddRequest? personRequest)
        {
            await personsService.AddPerson(personRequest);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("[action]/{personID:guid}")]
        [TypeFilter(typeof(TokenResultFilter))]
        public async Task<IActionResult> Update(Guid personID)
        {
            PersonResponse? personResponse = await personsService.GetPersonById(personID);
            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }

            PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();

            var countries = await countriesService.GetAllCountries();
            ViewBag.Countries = countries.Select(country =>
                new SelectListItem
                {
                    Text = country.CountryName,
                    Value = country.CountryID.ToString()
                }
            );

            return View(personUpdateRequest);
        }

        [HttpPost]
        [Route("[action]/{personID:guid}")]
        [TypeFilter(typeof(PersonCreateAndUpdatePostActionFilter))]
        [TypeFilter(typeof(TokenAuthorizationFilter))]
        public async Task<IActionResult> Update(PersonUpdateRequest? personRequest)
        {
            PersonResponse? existingPerson = await personsService.GetPersonById(personRequest!.PersonID);
            if (existingPerson == null)
            {
                return RedirectToAction("Index");
            }

            await personsService.UpdatePerson(personRequest);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("[action]/{personID:guid}")]
        public async Task<IActionResult> Delete(Guid personID)
        {
            PersonResponse? personResponse = await personsService.GetPersonById(personID);
            if (personResponse == null)
                return RedirectToAction("Index");

            return View(personResponse);
        }

        [HttpPost]
        [Route("[action]/{personID:guid}")]
        public async Task<IActionResult> Delete(PersonResponse personResponse)
        {
            PersonResponse? existingPerson = await personsService.GetPersonById(personResponse.PersonID);
            if (existingPerson == null)
                return RedirectToAction("Index");

            await personsService.DeletePerson(personResponse.PersonID);
            return RedirectToAction("Index");
        }
    }
}