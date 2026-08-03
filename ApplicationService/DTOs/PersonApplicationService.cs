using ApplicationService.DTOs.PersonDto;
using Model.DomainModel;
using Model.ServiceModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationService.DTOs
{
    public class PersonApplicationService
    {
        private readonly PersonServiceModel _personservicemodel;
        public PersonApplicationService()
        {
            _personservicemodel = new PersonServiceModel();
        }
        public List<GetPersonDto> GetAllPerson()
        {
            var p = _personservicemodel.SelectAll();
                var d= new List<GetPersonDto>();
            foreach (var item in p)
            {
                var getpersondto = new GetPersonDto()
                {
                    Id = item.ID,
                    FName = item.FirstName,
                    LName = item.LastName,
                };
                d.Add(getpersondto);
            }
            return d;
    }
        public void Insert(PostPersonDto postPersonDto)
        {
            var person = new Person()
            {
                FirstName = postPersonDto.FName,
                LastName = postPersonDto.LName,
            };
            _personservicemodel.Insert(person);
          
        }
        public void update(PostPersonDto postpersonupdate)
        {
            var person = new Person()
            {
                FirstName = postpersonupdate.FName,
                LastName = postpersonupdate.LName,
                ID = postpersonupdate.Id
            };
            _personservicemodel.Update(person);
        }
        public void Delete(int Id)
        {

        _personservicemodel.Delete(Id);
             
        }
}
}
