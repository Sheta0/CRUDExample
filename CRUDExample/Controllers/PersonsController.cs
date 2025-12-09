using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ServiceContracts.Contracts;
using ServiceContracts.DTOs;
using ServiceContracts.Enums;

namespace CRUDExample.Controllers
{
    [Route("[controller]")]
    public class PersonsController(IPersonsService personsService, ICountriesService countriesService) : Controller
    {
        [Route("[action]")]
        [Route("/")]
        public IActionResult Index(string searchBy, string? searchString, string sortBy = nameof(PersonResponse.PersonName), SortOrderOptions sortOrder = SortOrderOptions.ASC)
        {
            ViewBag.SearchFields = new Dictionary<string, string>()
            {
                { nameof(PersonResponse.PersonName), "Person Name" },
                { nameof(PersonResponse.Email), "Email"  },
                { nameof(PersonResponse.DateOfBirth), "Date Of Birth"   },
                { nameof(PersonResponse.Gender), "Gender"   },
                { nameof(PersonResponse.Country), "Country"   },
                { nameof(PersonResponse.Address), "Address"  },
            };

            List<PersonResponse> allPersons = personsService.GetFilteredPersons(searchBy, searchString);
            ViewBag.CurrentSearchBy = searchBy;
            ViewBag.CurrentSearchString = searchString;

            List<PersonResponse> sortedPersons = personsService.GetSortedPersons(allPersons, sortBy, sortOrder);
            ViewBag.CurrentSortBy = sortBy;
            ViewBag.CurrentSortOrder = sortOrder;

            return View(sortedPersons);
        }

        [HttpGet]
        [Route("[action]")]
        public IActionResult Create()
        {
            ViewBag.Countries = countriesService.GetAllCountries().Select(country =>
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
        public IActionResult Create(PersonAddRequest? personAddRequest)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = countriesService.GetAllCountries();

                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View(personAddRequest);
            }

            personsService.AddPerson(personAddRequest);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("[action]/{personID:guid}")]
        public IActionResult Update(Guid personID)
        {
            PersonResponse? personResponse = personsService.GetPersonById(personID);
            if (personResponse == null)
            {
                return RedirectToAction("Index");
            }

            PersonUpdateRequest personUpdateRequest = personResponse.ToPersonUpdateRequest();

            ViewBag.Countries = countriesService.GetAllCountries().Select(country =>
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
        public IActionResult Update(PersonUpdateRequest? personUpdateRequest)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Countries = countriesService.GetAllCountries().Select(country =>
                    new SelectListItem
                    {
                        Text = country.CountryName,
                        Value = country.CountryID.ToString()
                    }
                );

                ViewBag.Errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
                return View(personUpdateRequest);
            }

            PersonResponse? existingPerson = personsService.GetPersonById(personUpdateRequest!.PersonID);
            if (existingPerson == null)
            {
                return RedirectToAction("Index");
            }

            personsService.UpdatePerson(personUpdateRequest);
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("[action]/{personID:guid}")]
        public IActionResult Delete(Guid personID)
        {
            PersonResponse? personResponse = personsService.GetPersonById(personID);
            if (personResponse == null)
                return RedirectToAction("Index");

            return View(personResponse);
        }

        [HttpPost]
        [Route("[action]/{personID:guid}")]
        public IActionResult Delete(PersonResponse personResponse)
        {
            PersonResponse? existingPerson = personsService.GetPersonById(personResponse.PersonId);
            if (existingPerson == null)
                return RedirectToAction("Index");

            personsService.DeletePerson(personResponse.PersonId);
            return RedirectToAction("Index");
        }
    }
}