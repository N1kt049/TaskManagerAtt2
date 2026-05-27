using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class RUN
    {
        private TaskHandler taskHandler;
        private ConsoleGraphicsManager graphicsManager;
        private InputManager inputManager;
        private CommandStarter commandStarter;
        //думаю надо сделать отдельный класс для инпута - сделано\
        

        
        public void Run()
        {
            taskHandler = new TaskHandler();
            inputManager = new InputManager();
            graphicsManager = new ConsoleGraphicsManager();
            commandStarter = new CommandStarter(taskHandler,inputManager);
            while (true)
            {
                graphicsManager.ClearConsole();
                MainMenu();

                Console.WriteLine("Нажмите Enter...");
                Console.ReadLine();
            }
            
            
        }
        //перернес содздание комангд в отдельный скрипт что бы 
        private void MainMenu()
        {
            graphicsManager.StartGraphics(commandStarter.GetCommands());
            commandStarter.WaitInput(Console.ReadLine());
        }
    }

    class Programm
    {
        static void Main(string[] args)
        {
            RUN runClass = new RUN();
            runClass.Run();
            
        }
    }
}
