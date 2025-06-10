using DataModels.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.BindingModels
{
    public class RoomBindingModel: IRoomModel
    {
        public int Id { get; set; }
        public int Number { get; set; }
        public bool Available { get; set; }
        public int BuildingId { get; set; }


        // 1. Назначение лекционного класса
        public string? Purpose { get; set; }

        // 2. Категория помещения (по СНиП, ПУЭ)
        public string? Category { get; set; }

        // 3. Площадь общая (м²)
        public double? TotalArea { get; set; }

        // 4. Площадь, занимаемая оборудованием (ПК) (м²)
        public double? EquipmentArea { get; set; }

        // 7. Количество рабочих мест
        public int? NumberOfWorkstations { get; set; }

        // 8. Предельная нагрузка на перекрытие (кг/м²)
        public double? MaximumLoad { get; set; }

        // 9. Вид освещения
        public string? LightingType { get; set; }

        // 10. Освещенность (лк)
        public double? Illuminance { get; set; }

        // 11. Система вентиляции
        public string? VentilationSystem { get; set; }

        // 12. Система отопления
        public string? HeatingSystem { get; set; }

        // 13. Температура и влажность
        public string? TemperatureAndHumidity { get; set; }

        // 14. Система водоснабжения
        public string? WaterSupplySystem { get; set; }

        // 15. Система канализации
        public string? SewageSystem { get; set; }

        // 16. Наличие централизованных разводок
        public string? CentralizedPipelines { get; set; }

        // 17. Система защиты электроустановок и электрооборудования
        public string? ElectricalProtectionSystem { get; set; }

        // 18. Наличие сигнализации
        public string? AlarmSystem { get; set; }

        // 19. Предохранительная техника
        public string? ProtectiveEquipment { get; set; }

        // 20. Система или средства пожаротушения
        public string? FireExtinguishingSystem { get; set; }

        // 21. Наличие средств оказания первой доврачебной помощи
        public string? FirstAidKit { get; set; }
        public string? ImageString { get; set; }
    }
}
