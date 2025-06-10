using DataModels.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contracts.ViewModels
{
    public class RoomViewModel:IRoomModel
    {
        public int Id { get; set; }

        [DisplayName("Номер аудитории")]
        public int Number { get; set; }

        [DisplayName("В эксплуатации")]
        public bool Available { get; set; }

        public int BuildingId { get; set; }

        [DisplayName("Номер корпуса")]
        public int BuildingNumber { get; set; }

        public string DisplayString => $"{BuildingNumber}-{Number}";

        [DisplayName("Назначение")]
        public string? Purpose { get; set; }

        [DisplayName("Категория помещения")]
        public string? Category { get; set; }

        [DisplayName("Площадь общая")]
        public double? TotalArea { get; set; }

        [DisplayName("Площадь, занимаемая оборудованием")]
        public double? EquipmentArea { get; set; }

        [DisplayName("Количество рабочих мест")]
        public int? NumberOfWorkstations { get; set; }

        [DisplayName("Предельная нагрузка на перекрытие")]
        public double? MaximumLoad { get; set; }

        [DisplayName("Вид освещения")]
        public string? LightingType { get; set; }

        [DisplayName("Освещенность")]
        public double? Illuminance { get; set; }

        [DisplayName("Система вентиляции")]
        public string? VentilationSystem { get; set; }

        [DisplayName("Система отопления")]
        public string? HeatingSystem { get; set; }

        [DisplayName("Температура и влажность")]
        public string? TemperatureAndHumidity { get; set; }

        [DisplayName("Система водоснабжения")]
        public string? WaterSupplySystem { get; set; }

        [DisplayName("Система канализации")] 
        public string? SewageSystem { get; set; }

        [DisplayName("Наличие централизованных разводок")]
        public string? CentralizedPipelines { get; set; }

        [DisplayName("Система защиты электроустановок и электрооборудования")]
        public string? ElectricalProtectionSystem { get; set; }

        [DisplayName("Наличие сигнализации")]
        public string? AlarmSystem { get; set; }

        [DisplayName("Предохранительная техника")]
        public string? ProtectiveEquipment { get; set; }

        [DisplayName("Система или средства пожаротушения")]
        public string? FireExtinguishingSystem { get; set; }

        [DisplayName("Наличие средств оказания первой доврачебной помощи")]
        public string? FirstAidKit { get; set; }
        public string? ImageString { get; set; }
    }
}
