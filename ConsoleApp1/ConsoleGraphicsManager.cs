using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;

namespace ConsoleApp1
{
    internal class ConsoleGraphicsManager
    {

        //private List<Command> commands; я сделаю отдельный класс который будет роботать с командами

        //public ConsoleGraphicsManager(List<Command> commands)
        //{
        //    this.commands = commands;
        //}

        public void StartGraphics(List<Command> commands)
        {
            Console.WriteLine("Добро пожаловать в менеджер задач");
            Console.WriteLine("Выберете команду");
            ShowAllCommands(commands);// я думаю что так как нет определененного порядка вывода команд то для того что бы с
                                      // опоставить команды с их порядкомым номером можно сделать что то по типу
                                      // пристваивания для каждой команды ее номер и она подписыватеся на ивет от этого номера
                                      //как будто бы это можно реализовать

            //Реализовать как мне добавить и проинициализировать комманды для листа с коммандами. Он же должен на что то ссылваться 

        }
        public void ShowAllCommands(List<Command> commands)
        {

            for (int i = 0; i < commands.Count; i++)
            {
                Console.WriteLine(commands[i].GetSTR() + ". " + commands[i].name);
            }
        }

        public void ClearConsole()
        {
            Console.Clear();
        }



    }

    internal interface ICommand
    {
        // задумывается что тут от этого интерфейса будут наследоватся классы команд через которые будет проходить обращение к классу TaskHander по всяким поводам
        //   думаю что это можно назватьь интерфейсом управления
        public void RunCommand();

    }
    internal abstract class Command : ICommand
    {

        protected TaskHandler taskHandler;// надо сделать Конструктор в котором эта переменная будет определяться 
        protected string inputButton;


        protected Command(TaskHandler taskHandler, string inputButton)
        {
            this.taskHandler = taskHandler;
            this.inputButton = inputButton;
        }


        public abstract string name { get; }
        public abstract void RunCommand();
        public string GetSTR()
        {
            return inputButton;
        }





    }

    internal class PrintTasks : Command
    {
        //нужно создать конструктор через который будет передаваться ссылка на такс хендлер и почитать про наследство конструкторов


        public override string name => "Вывести все задания";

        public PrintTasks(TaskHandler taskHandler, string inputButton) : base(taskHandler, inputButton)
        {

        }
        public void PrintAllTasks()
        {
            Console.WriteLine("Список задач:");
            List<SimpleTask> tasks = taskHandler.GetTasks();
            if (tasks == null || tasks.Count == 0)
            {
                Console.WriteLine("Список задач пуст");
                return;
            }
            foreach (SimpleTask task in tasks)
            {


                PrintTaskData(tasks, task);

            }
        }

        private void PrintTaskData(List<SimpleTask> tasks,SimpleTask task)
        {
            Console.WriteLine(tasks.IndexOf(task) + 1 + ". " + task.GetName() + "- " + task.GetTaskStatus());
        }
        public override void RunCommand()
        {
            PrintAllTasks();
        }


    }

    internal class AddNewTask : Command
    {

        public override string name { get { return "Добавить новое задание"; } }
        public AddNewTask(TaskHandler taskHandler, string inputButton)
            : base(taskHandler, inputButton)
        {

        }

        public override void RunCommand()
        {
            CreateAndAddNewTask();
        }
        public void CreateAndAddNewTask()
        {
            Console.WriteLine(" ");
            //надо как то реализовать ввод данных в этом методе для новой новой задаче
            //ну вообще обычно в таких прогах открывается окно в котором прям вводиться напрямуя название и описание 
            // можно сделать класс который будет обрабатывать инпут и возвращать его вызывателю 
            Console.WriteLine("Введите задачу:");
            SimpleTask newTask = new SimpleTask();
            newTask.SetName();
            taskHandler.AddTask(newTask);


        }

    }

    internal class Exit : Command
    {
        public override string name { get { return "Выход"; } }

        public override void RunCommand()
        {
            CloseProgramm();
        }
        public Exit(TaskHandler taskHandler, string inputButton)
           : base(taskHandler, inputButton)
        {

        }

        private void CloseProgramm()
        {
            List<SimpleTask> tasks = taskHandler.GetTasks();
            string json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("data.json", json);

            Environment.Exit(0);
        }
    }


    internal class DeleteTask : PrintTasks
    {
        public override string name { get { return "Удалить задачу"; } }

        public override void RunCommand()
        {
            DeleteTaskByNumber();
        }

        public DeleteTask(TaskHandler taskHandler, string inputButton) : base(taskHandler, inputButton)
        {

        }

        private void DeleteTaskByNumber()
        {
            PrintAllTasks();
            Console.WriteLine("Введите номер задачи которую хотите удалить:");
            int taskId = Convert.ToInt32(Console.ReadLine());
            taskHandler.RemoveTask(taskId);
            Console.WriteLine("Задача номер " + taskId + " удалена");
            PrintAllTasks();


        }
    }

    internal class ChangeTaskStatus : PrintTasks
    {
        public override string name { get { return "Поменять статус задачи"; } }

        public override void RunCommand()
        {
            Do();
        }

        public ChangeTaskStatus(TaskHandler taskHandler, string inputButton) : base(taskHandler, inputButton) 
        {


        }

        private void Do()
        {
            //выбираем задачу и изменяем ее стаутс на противоположный 
            Console.WriteLine("Введите номер задачи статус которой хотите поменять");
            PrintAllTasks();
            int taskNumber = Convert.ToInt32(Console.ReadLine());

            taskHandler.ChangeTaskStatus(taskNumber - 1);
        }
       


    

    }
}
