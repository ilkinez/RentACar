using RentACar.Business.DTOs.Car;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.Business.Interfaces
{
    public interface ICarService
    {
        List<GetCarDto> GetCars(int page, int size);
        void Add(AddCarDto car);
        void Update(UpdateCarDto car);
        void Delete(int id);
        GetCarDto GetCarBrand(string brand);
    }
}
