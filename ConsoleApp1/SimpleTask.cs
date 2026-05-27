using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SimpleTask
    {
        //private int id;
        public string Name { get; set; }
        public string Description { get; set; }

        public Status isComplete { get; set; } 

        public SimpleTask() 
        {
            //this.id = id;
            //this.name = name;
            //this.description = description;
            isComplete = Status.Uncomplete;   
        }
        
        
        public string GetName()
        {
            return Name;
        }
        public string getDescription()
        {

            return Description;
        }

        
        public string GetTaskStatus()
        {
           switch (isComplete) {
                case Status.Complete:return "Выполнено";
                case Status.Uncomplete:return "Невыполнено";
                case Status.InProgress: return "В процессе";
           }
            return "Невыполнено";
        }
        public void SetName()
        {
            string name = Console.ReadLine();

            if (name == null)
            {
                name = "Задание";
                return;
            }

            if (name.Length > 150)
            {
                Console.WriteLine("Максимальная длинна - 150 символов");
                name = name.Substring(0, 150);
                Name = name;
                return;
            }
            
                Name = name;
            
        }
        public void SetDescription(string description)
        {
            if (description == null)
            {
                Description = "";
            }
            else if (description.Length > 1500) {
                Console.WriteLine("Максимальная длинна описания - 1500");
                Description = description.Substring(0,1500);
            }
        }


        

    }
}


public enum Status
{
    Uncomplete,
    InProgress,
    Complete
}
