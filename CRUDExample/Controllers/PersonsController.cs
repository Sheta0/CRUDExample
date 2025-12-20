using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;

namespace CRUDExample.Controllers
{
    [Route("[controller]")]
    public class PersonsController(IPersonsService personsService, ICountriesService countriesService, ILogger<PersonsController> logger) : Controller
    {
        [Route("[action]")]
        [Route("/")]
        public async Task<IActionResult> Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
        {
            logger.LogInformation("Index action method of PersonsController called");
            logger.LogDebug($"SearchBy: {searchBy}, SearchString: {searchString}, SortBy: {sortBy}, SortOrder: {sortOrder}");

            ViewBag.SearchFields = new Dictionary<string, string>()
            {
                { nameof(PersonResponse.PersonName), "Person Name" },
                { nameof(PersonResponse.Email), "Email"  },
                { nameof(PersonResponse.DateOfBirth), "Date Of Birth"   },
                { nameof(PersonResponse.Gender), "Gender"   },
                { nameof(PersonResponse.Country), "Country"   },
                { nameof(PersonResponse.Address), "Address"  },
            };

            List<PersonResponse> allPersons = await personsService.GetFilteredPersons(searchBy, searchString);
            ViewBag.CurrentSearchBy = searchBy;
            ViewBag.CurrentSearchString = searchString;

            List<PersonResponse> sortedPersons = await personsService.GetSortedPersons(allPersons, sortBy, sortOrder);
            ViewBag.CurrentSortBy = sortBy;
            ViewBag.CurrentSortOrder = sortOrder;

            return View(sortedPersons);
        }

        [HttpGet]
        [Route("[action]")]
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
        public async Task<IActionResult> Create(PersonAddRequest? personAddRequest)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = await countriesService.GetAllCountries();

                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View(personAddRequest);
            }

            await personsService.AddPerson(personAddRequest);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("[action]/{personID:guid}")]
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
        public async Task<IActionResult> Update(PersonUpdateRequest? personUpdateRequest)
        {
            if (!ModelState.IsValid)
            {
                var countries = await countriesService.GetAllCountries();
                ViewBag.Countries = countries.Select(country =>
                    new SelectListItem
                    {
                        Text = country.CountryName,
                        Value = country.CountryID.ToString()
                    }
                );

                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View(personUpdateRequest);
            }

            PersonResponse? existingPerson = await personsService.GetPersonById(personUpdateRequest!.PersonID);
            if (existingPerson == null)
            {
                return RedirectToAction("Index");
            }

            await personsService.UpdatePerson(personUpdateRequest);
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