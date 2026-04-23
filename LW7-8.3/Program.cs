using System;

namespace FacadeTask
{

    class PowerSupply
    {
        public void SupplyPower() => Console.WriteLine("Блок живлення: Подано напругу на материнську плату.");
    }

    class CPU
    {
        public void Freeze() => Console.WriteLine("Процесор: Зупинка всіх поточних процесів (очікування команд).");
        public void Jump(long position) => Console.WriteLine($"Процесор: Перехід до адреси {position} у пам'яті.");
        public void Execute() => Console.WriteLine("Процесор: Початок виконання інструкцій ОС.");
    }

    class Memory
    {
        public void Load(long position, byte[] data) =>
            Console.WriteLine($"Оперативна пам'ять: Завантажено {data.Length} байт системних даних за адресою {position}.");
    }

    class HardDrive
    {
        public byte[] Read(long lba, int size)
        {
            Console.WriteLine($"Жорсткий диск: Читання {size} байт завантажувального сектора {lba}.");
            return new byte[size]; 
        }
    }


    class ComputerFacade
    {
        private const long BOOT_ADDRESS = 0x00000000;
        private const long BOOT_SECTOR = 0x0B00;
        private const int SECTOR_SIZE = 512;

        private readonly PowerSupply _powerSupply;
        private readonly CPU _cpu;
        private readonly Memory _memory;
        private readonly HardDrive _hardDrive;

        public ComputerFacade()
        {
            _powerSupply = new PowerSupply();
            _cpu = new CPU();
            _memory = new Memory();
            _hardDrive = new HardDrive();
        }

        public void TurnOn()
        {
            Console.WriteLine("=== Натиснуто кнопку ввімкнення комп'ютера ===");

            _powerSupply.SupplyPower();
            _cpu.Freeze();
            byte[] bootData = _hardDrive.Read(BOOT_SECTOR, SECTOR_SIZE);
            _memory.Load(BOOT_ADDRESS, bootData);
            _cpu.Jump(BOOT_ADDRESS);
            _cpu.Execute();

            Console.WriteLine("=== Комп'ютер успішно запущено та готовий до роботи! ===\n");
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            ComputerFacade myComputer = new ComputerFacade();

            myComputer.TurnOn();

            Console.ReadKey();
        }
    }
}