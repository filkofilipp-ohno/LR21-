using System.Text.RegularExpressions;

switch (Convert.ToInt32(Console.ReadLine()))
{
    case 1:
        string pattern = @"\b\w+?\b"; 
        /* Начинается в начальной границе(начало строки, после пробела или перед пробелом или конец строки)
            * затем проверяет чтобы была хотя бы 1 буква(Т.к. ленивый из-за знака вопроса)
            * Затем кончается в следующей границе(Конец слова)

            * Данный шаблон ищет все слова
        */
        string ff = "fdf fdf fdf ggg dddd . . и и";
        ff = Regex.Replace(ff, pattern, "hi!");
        Console.WriteLine(ff);
        break;
    case 2:
        string ppppppp = @"(2023-09-(0[1-9]|[1-2]\d|30))|(([0-1]\d|2[0-3]):([0-5]\d))";
        string text = "Текст 5\r\nСегодня, 2023-09-27, будет насыщен событиями. Встреча в 14:45, затем звонок по номеру +375(33)2321517. Вечером, после 18:30, посещу интересное событие. Если у вас вопросы, напишите на support@example.com.\r\n";
        Console.WriteLine(text);
        Console.WriteLine(Regex.Replace(text,ppppppp,"*******"));
        break;
    case 3:
        string tex = "Текст 3\r\nВ светлом утре 31.10.2022, 21.12.2023, 31.10.2027, 01.01.2022 07:45, Александр встречает новый день с номером +375295768484 на экране своего смартфона. Время для него — это не просто цифры на часах, но возможность создать что-то удивительное. Государственный номер 85-71 МИВ его велосипеда мерцает на утреннем солнце, как предвестие успешного дня.\r\n";
        string patern = @"(0[1-9]|[1-2]\d|3[0-1])[.](0[1-9]|1[0-2])[.](19\d\d|20([0-1]\d|2[0-3]))";
        string match = Regex.Match(tex, patern).ToString();
        string time, timer;
        var mas = Regex.Matches(tex,patern);
        for(int i = 0;i<mas.Count;i++)
        {
            timer = mas[i].Value;
            match = mas[i].Value;
            if (match[0..2] == "01")
            {
                match = "31" + match[2..];
                if (match[3..5] == "01")
                {
                    Console.WriteLine("dd");
                    match = match[0..3] + "12." + (Convert.ToInt16(match[6..]) - 1);
                }
                else
                {
                    time = (Convert.ToInt16(match[3..5]) - 1).ToString();
                    if (Convert.ToInt16(time) < 10)
                    {
                        time = "0" + time;
                    }
                    match = match[0..3] + time + match[5..];
                }
            }
            else
            {
                time = (Convert.ToInt16(match[0..2]) - 1).ToString();
                if (Convert.ToInt16(time) < 10)
                {
                    time = "0" + time;
                }
                match = time + match[2..];
            }
            tex = tex.Replace(timer, match);
        }
        Console.WriteLine(tex);
        break;

        
}