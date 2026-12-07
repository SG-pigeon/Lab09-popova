//Task 1
// int lessonNumber = 5;
// int totalLessons = 1;

// while (lessonNumber >= totalLessons) {
//     Console.WriteLine($"Пара {lessonNumber}");
//     lessonNumber--;
// }

// Console.WriteLine("Пары закончились");

// Task 2
// Console.WriteLine("Введите оценки по одной, для завершения введите -1:");
// int count = 0;
// int grade = int.Parse(Console.ReadLine());

// while (grade != -1) {
//     Console.WriteLine($"Оценка принята: {grade}");
//     count++;
//     grade = int.Parse(Console.ReadLine());
// }

// Console.WriteLine("Ввод завершён");
// Console.WriteLine($"Количество оценок: {count}");

//Task 3
// int sum = 0;
// int count = 0;

// Console.WriteLine("Введите оценки, для завершения введите -1:");
// int grade = int.Parse(Console.ReadLine());
// int maxGrade = grade;

// while (grade != -1) {
//     sum += grade;
//     count++;

//     if (grade > maxGrade) {
//         maxGrade = grade;
//     }

//     grade = int.Parse(Console.ReadLine());
// }

// if (count > 0) {
//     Console.WriteLine($"Средний балл: {(double)sum / count}");
//     Console.WriteLine($"Наибольшая оценка: {maxGrade}");
// } else {
//     Console.WriteLine("Оценок не было введено");
// }

//Task 4
// string correctPassword = "qwerty123";
// int failedAttempts = 0;

// while (true) {
//     Console.Write("Введите пароль от личного кабинета: ");
//     string password = Console.ReadLine();

//     if (password == correctPassword) {
//         Console.WriteLine("Доступ разрешён");
//         Console.WriteLine($"Количество неудачных попыток: {failedAttempts}");
//         break;
//     }

//     failedAttempts++;
//     Console.WriteLine("Неверный пароль, попробуйте снова");
// }

//Task 5
// string answer;

// do {
//     Console.Write("Введите дату посещения (например, 01.09): ");
//     string date = Console.ReadLine();
//     Console.WriteLine($"Запись добавлена: {date}");

//     Console.Write("Добавить ещё одну запись? (да/нет): ");
//     answer = Console.ReadLine();
// } while (answer == "да");

// Console.WriteLine("Дневник сохранён");

//solo task A
// int N = 7;
// int i = 1;

// while (i <= 10) {
//     Console.WriteLine($"{N} * {i} = {N * i}");
//     i++;
// }

// //solo task Г
// while (true) 
// {
//     Console.Write("Введите целое число: ");
//     int number = int.Parse(Console.ReadLine());

//     if (number % 7 == 0) {
//         Console.WriteLine("Найдено!");
//         break;
//     }
// }

//Individual var 1
// int Num = 30;

// for (int i = 1; i <= Num; i++) {
//     if (i % 3 == 0) {
//         Console.WriteLine(i);
//     }
// }

//Individual var 4
// int N = 4;

// for (int i = 1; i <= N; i++) {
//     for (int j = 1; j <= i; j++) {
//         Console.Write("*");
//     }

//     Console.WriteLine();
// }