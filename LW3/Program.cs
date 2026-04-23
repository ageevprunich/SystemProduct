using System;
using System.Collections.Generic;

namespace PrototypeTask
{
    public class Case
    {
        public string Manufacturer { get; set; }
        public string FormFactor { get; set; }
        public Case Clone() => (Case)this.MemberwiseClone();
    }

    public class RAM
    {
        public string Manufacturer { get; set; }
        public int CapacityGB { get; set; }
        public RAM Clone() => (RAM)this.MemberwiseClone();
    }

    public class HDD
    {
        public string Manufacturer { get; set; }
        public string Type { get; set; }
        public int CapacityGB { get; set; }
        public HDD Clone() => (HDD)this.MemberwiseClone();
    }

    public class Motherboard
    {
        public string Manufacturer { get; set; }
        public string Socket { get; set; }
        public Motherboard Clone() => (Motherboard)this.MemberwiseClone();
    }

    public class CPU
    {
        public string Manufacturer { get; set; }
        public int Cores { get; set; }
        public double FrequencyGHz { get; set; }
        public CPU Clone() => (CPU)this.MemberwiseClone();
    }

    public class GPU
    {
        public string Manufacturer { get; set; }
        public int MemoryGB { get; set; }
        public GPU Clone() => (GPU)this.MemberwiseClone();
    }

    public class Monitor
    {
        public string Manufacturer { get; set; }
        public double Diagonal { get; set; }
        public Monitor Clone() => (Monitor)this.MemberwiseClone();
    }

    public abstract class PCPrototype
    {
        public abstract PCPrototype Clone();
    }

    public class PersonalComputer : PCPrototype
    {
        public Case PcCase { get; set; }
        public RAM PcRAM { get; set; }
        public HDD PcHdd { get; set; }
        public Motherboard PcMotherboard { get; set; }
        public CPU PcCpu { get; set; }
        public GPU PcGpu { get; set; }
        public Monitor PcMonitor { get; set; }

        public override PCPrototype Clone()
        {
            PersonalComputer clone = (PersonalComputer)this.MemberwiseClone();

            clone.PcCase = this.PcCase.Clone();
            clone.PcRAM = this.PcRAM.Clone();
            clone.PcHdd = this.PcHdd.Clone();
            clone.PcMotherboard = this.PcMotherboard.Clone();
            clone.PcCpu = this.PcCpu.Clone();
            clone.PcGpu = this.PcGpu.Clone();
            clone.PcMonitor = this.PcMonitor.Clone();

            return clone;
        }

        public void PrintConfiguration(string pcName)
        {
            Console.WriteLine($"\n=== Конфігурація: {pcName} ===");
            Console.WriteLine($"Корпус: {PcCase.Manufacturer} ({PcCase.FormFactor})");
            Console.WriteLine($"Мат. плата: {PcMotherboard.Manufacturer} (Socket {PcMotherboard.Socket})");
            Console.WriteLine($"Процесор: {PcCpu.Manufacturer} ({PcCpu.Cores} ядра, {PcCpu.FrequencyGHz} GHz)");
            Console.WriteLine($"ОЗП: {PcRAM.Manufacturer} ({PcRAM.CapacityGB} GB)");
            Console.WriteLine($"Відеокарта: {PcGpu.Manufacturer} ({PcGpu.MemoryGB} GB)");
            Console.WriteLine($"Накопичувач: {PcHdd.Manufacturer} {PcHdd.Type} ({PcHdd.CapacityGB} GB)");
            Console.WriteLine($"Монітор: {PcMonitor.Manufacturer} ({PcMonitor.Diagonal}\")");
            Console.WriteLine("======================================");
        }
    }

    public class PCConfigurator
    {
        private Dictionary<string, PersonalComputer> _prototypes = new Dictionary<string, PersonalComputer>();

        public PCConfigurator()
        {
            _prototypes["Office"] = new PersonalComputer
            {
                PcCase = new Case { Manufacturer = "Dell", FormFactor = "Mini-Tower" },
                PcMotherboard = new Motherboard { Manufacturer = "Asus", Socket = "LGA1200" },
                PcCpu = new CPU { Manufacturer = "Intel", Cores = 2, FrequencyGHz = 3.2 },
                PcRAM = new RAM { Manufacturer = "Crucial", CapacityGB = 8 },
                PcGpu = new GPU { Manufacturer = "Intel", MemoryGB = 1 },
                PcHdd = new HDD { Manufacturer = "WD", Type = "HDD", CapacityGB = 500 },
                PcMonitor = new Monitor { Manufacturer = "LG", Diagonal = 21.5 }
            };

            _prototypes["Gaming"] = new PersonalComputer
            {
                PcCase = new Case { Manufacturer = "NZXT", FormFactor = "Mid-Tower" },
                PcMotherboard = new Motherboard { Manufacturer = "MSI", Socket = "AM5" },
                PcCpu = new CPU { Manufacturer = "AMD", Cores = 8, FrequencyGHz = 4.5 },
                PcRAM = new RAM { Manufacturer = "Corsair", CapacityGB = 32 },
                PcGpu = new GPU { Manufacturer = "NVIDIA", MemoryGB = 12 },
                PcHdd = new HDD { Manufacturer = "Samsung", Type = "SSD M.2", CapacityGB = 2000 },
                PcMonitor = new Monitor { Manufacturer = "Asus ROG", Diagonal = 27.0 }
            };

            _prototypes["Home"] = new PersonalComputer
            {
                PcCase = new Case { Manufacturer = "Cooler Master", FormFactor = "Micro-ATX" },
                PcMotherboard = new Motherboard { Manufacturer = "Gigabyte", Socket = "AM4" },
                PcCpu = new CPU { Manufacturer = "AMD", Cores = 4, FrequencyGHz = 3.6 },
                PcRAM = new RAM { Manufacturer = "Kingston", CapacityGB = 16 },
                PcGpu = new GPU { Manufacturer = "NVIDIA", MemoryGB = 4 },
                PcHdd = new HDD { Manufacturer = "Crucial", Type = "SSD", CapacityGB = 1000 },
                PcMonitor = new Monitor { Manufacturer = "Samsung", Diagonal = 24.0 }
            };
        }

        public PersonalComputer GetPC(string type)
        {
            if (_prototypes.ContainsKey(type))
            {
                return (PersonalComputer)_prototypes[type].Clone();
            }
            throw new ArgumentException("Такої конфігурації не існує!");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            PCConfigurator configurator = new PCConfigurator();

            Console.WriteLine("--- Створення стандартних ПК (Клонування) ---");
            PersonalComputer myGamingPC = configurator.GetPC("Gaming");
            myGamingPC.PrintConfiguration("Мій Ігровий ПК (Стандарт)");

            PersonalComputer customOfficePC = configurator.GetPC("Office");
            customOfficePC.PcRAM.CapacityGB = 16;
            customOfficePC.PrintConfiguration("Кастомний Офісний ПК (Модифікований клон)");

            PersonalComputer standardOfficePC = configurator.GetPC("Office");
            standardOfficePC.PrintConfiguration("Новий Офісний ПК (Перевірка оригіналу)");

            Console.ReadKey();
        }
    }
}