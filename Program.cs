//Task 1
// int totalExercises = 8;

// for (int number = totalExercises; number >= 1; number--) {
//     Console.WriteLine($"Упражнение {number}");
// }

// Console.WriteLine("Домашнее задание готово");

// Task 2
// for (int room = 5; room <= 50; room += 5) {
//     Console.WriteLine($"Кабинет {room}");
// }

//Task 3
int totalWeeks = 3;

for (int week = 1; week <= totalWeeks; week++) {
    for (int day = 1; day <= 5; day++) {
        Console.WriteLine($"Неделя {week}, день {day}");
    }

    Console.WriteLine("^_^");
}

//Task 4
int skipped = 0;

for (int ticket = 1; ticket <= 30; ticket++) {
    if (ticket == 4 || ticket == 12 || ticket == 19) {
        skipped++;
        continue;
    }

    Console.WriteLine($"Первый доступный билет: {ticket}");
    Console.WriteLine($"Количество пропущенных билетов: {skipped}");
    break;
}

//Task 5
// for (; ; ) {
//     Console.Write("Введите код группы (для выхода — «выход»): ");
//     string groupCode = Console.ReadLine();

//     if (groupCode == "выход") {
//         break;
//     }

//     Console.WriteLine($"Записан код группы: {groupCode}");
// }

// Console.WriteLine("Работа с журналом завершена");

//task Б
// for (int a = 100; a >= 0; a -= 10) {
//     Console.WriteLine(a);
// }

// task B
// for (int i = 1; i <= 9; i++) {
//     for (int j = 1; j <= 9; j++) {
//         Console.Write($"{i} * {j} = {i * j}\t");
//     }
//     Console.WriteLine();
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