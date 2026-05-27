using System;
using System.Collections.Generic;

using System.IO;
using System.IO.Enumeration;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.Json;


namespace ConsoleApp1
{
    internal class TaskHandler
    {
        private const string FILE_NAME = "data.json";
        private List<SimpleTask> addedTasks;

        public TaskHandler()
        {

            addedTasks = OnInitialization();
        }
        public void CreateEmptyTask()
        {
            SimpleTask newTask = new SimpleTask();

        }

        private List<SimpleTask> OnInitialization()
        {
            string json = File.ReadAllText(FILE_NAME);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<SimpleTask>();
            }

            List<SimpleTask> data = JsonSerializer.Deserialize<List<SimpleTask>>(json);

            if (data != null && data.Count > 0)
            {
                return data;
            }

            return new List<SimpleTask>();

        }
// мне нужно сделать что бы данные доставались из файла и изменялся файл когда добавлябтся или удаляются 
        public void AddTask(SimpleTask newTask)
        {
            if (newTask == null )
            {
                Console.WriteLine("Некоректная задача");
                return;
            }
            
            addedTasks.Add(newTask);

        }
        public void RemoveTask(int id)
        {
            addedTasks.RemoveAt(id - 1);
        }
        
        public List<SimpleTask> GetTasks()
        {
            return addedTasks;
        }

        public void ChangeTaskStatus(int taskNumber)
        {
            
            bool StatusChanged = false;
            while (!StatusChanged)
            {
                Console.WriteLine("Введите номер статуса если хотите выйти то введите 1000");
                for (int i = 0; i < Convert.ToInt32(Status.Complete) + 1; i++)
                {
                    Console.WriteLine(i  + " - " + Enum.GetNames(typeof(Status))[i]);
                }
                int taskStatusNumber = Convert.ToInt32(Console.ReadLine());
                if (taskStatusNumber == 1000) { return; }

                if (taskStatusNumber >= 0 && taskStatusNumber < Enum.GetNames(typeof(Status)).Length)
                {

                    addedTasks[taskNumber].isComplete = (Status)Enum.GetValues(typeof(Status)).GetValue(taskStatusNumber);
                    Console.WriteLine("Изменен статус задачи");
                    
                    Console.WriteLine(addedTasks[taskNumber].Name + " - " + addedTasks[taskNumber].isComplete);
                    StatusChanged = true;
                }
                else
                {
                    Console.WriteLine("Вы неправельно ввели номер статуса задачи!");

                }
            }


        }
    }
}
