using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class CommandStarter
    {
        private InputManager inputManager;
        private List<Command> commands;

       
        public CommandStarter(TaskHandler taskHandler,InputManager inputManager)
        {
            this.inputManager = inputManager;
            commands = CreateListOfCommands(taskHandler);
             
        }
        private List<Command> CreateListOfCommands(TaskHandler taskHandler)
        {
            List<Command> commands = new List<Command>();
            commands.Add(new PrintTasks(taskHandler,"1"));//добавить сюда все нужные команды
            commands.Add(new AddNewTask(taskHandler,"2"));
            commands.Add(new ChangeTaskStatus(taskHandler,"3"));
            commands.Add(new DeleteTask(taskHandler,"4"));
            commands.Add(new Exit(taskHandler,"5"));
            return commands;
        }
        
        public void WaitInput(string input)
        {
            foreach (Command command in commands)
            { 
                if (command.GetSTR() == input)
                {
                    command.RunCommand();
                }
            }
                
        }
        public List<Command> GetCommands()
        {
            if (commands == null)
            {
                return new List<Command>();
            }
            return commands;
        }
    }
}
