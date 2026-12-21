using RentACar.Business.DTOs.Car;
using RentACar.Business.Interfaces;
using RentACar.Business.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace RentACar.ConsoleApp.Controllers
{
    public class CarController
    {
        readonly ICarService _carService;

        public CarController()
                {
            _carService = new CarService();
                }
        public void Add(AddCarDto car)
        {          
            try
            {
                _carService.Add(car);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
