using RentACar.Business.DTOs.Car;
using RentACar.Business.Exceptions;
using RentACar.Business.Interfaces;
using RentACar.Core.Entities;
using RentACar.Data.Contexts;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Business.Services
{
    public class CarService : ICarService
    {
        public void Add(AddCarDto car)
        {
            if(car.Brand.Trim() is null)
            {
                throw new ValidationException("Brand is empty");
            }
            if(car.Model.Trim() is null)
            {
                throw new ValidationException("Model is empty");
            }

            Car new_car = new Car()
            {
                Brand = car.Brand,
                Model = car.Model,
                DailyPrice = car.DailyPrice,
                Year = car.Year,
                Fuel = car.Fuel
            };

            RentACarContext.Cars.Add(new_car);
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public GetCarDto GetCarBrand(string brand)
        {
            throw new NotImplementedException();
        }

        public List<GetCarDto> GetCars(int page, int size)
        {
            return RentACarContext.Cars.Select(c=> new GetCarDto
            {
                Brand=c.Brand,
                Model=c.Model,
                Year=c.Year,
                Fuel=c.Fuel,
                DailyPrice=c.DailyPrice,
            }).ToList();
        }

        public void Update(UpdateCarDto car)
        {
            throw new NotImplementedException();
        }
    }
}
