//Ich habe mit das Gerüst des Programms angefangen.
using System.ComponentModel.Design;

Console.WriteLine("==========================");
Console.WriteLine("Wilkommen zum Mega Quiz!");
Console.WriteLine("==========================");
Console.WriteLine();
Console.WriteLine("Teste dein Wissen.");
Console.WriteLine("Beanworte Fragen und sammle viele Punkte!");
Console.WriteLine();

Console.WriteLine("Wähle eine Stufe aus:");
Console.WriteLine("1. Einfach");
Console.WriteLine("2. Mittel");
string difficulty = Convert.ToString(Console.ReadLine());

Console.WriteLine();
Console.WriteLine();
Console.WriteLine("Wir haben verschiedene Themen:");
Console.WriteLine("1. Informatik");
Console.WriteLine("2. Fussball");
Console.WriteLine("3. Geografie");
Console.WriteLine("4. Chemie");
Console.WriteLine("5. Mathematik");


//Variable Für die Anzahl Punkte
int points = 0;

//Auswahl der Themen
//Wir wollen die theme Variable auch ausserhalb des Codes benutzen.
string theme = "";

//Wenn eine ungültige eingabe eingegeben wird,soll die Frage erneut gefragt werden
bool valid = false;
if (difficulty == "1")
{
    while (valid == false)
    {
        Console.WriteLine("Wähle etwas aus! (1-5)");
        theme = Console.ReadLine();
        //Damit die Auswahl der Themen nicht nur die Nummer sagt sondern der Name, erstelle ich dafür eine If-Schleife.
        if (theme == "1")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Informatik entschieden. Na dann hoffe ich das du deine Module gut bearbeitet hast. Viel Erfolg!");
        }
        else if (theme == "2")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Fussball entschieden. Na dann bist du ja sportlich unterwegs. Viel Erfolg!");
        }
        else if (theme == "3")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Geografie entschieden. Ich hoffe du weisst viel über unsere Welt. Viel erfolg!");
        }
        else if (theme == "4")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Chemie entschieden. Ich finde dieses Thema sehr kompliziert. Viel erfolg!");
        }
        else if (theme == "5")
        {
            valid = true;
            Console.WriteLine("Du hast dich für Mathematik entschieden. Viel Spass beim Rechnen!");
        }
        else
        {
            Console.WriteLine("\tUngültige Eingabe. Versuche es bitte neu.");
        }
    }

    //Erste Quizfrage Programmieren
    Console.WriteLine();

    // durch diese If schleife, kann man die frage am gewählten Thema anpassen.
    if (theme == "1")
    {
        Console.WriteLine("Frage 1: Was bedeutet C#?");
        Console.WriteLine("1. Eine Programmiersprache");
        Console.WriteLine("2. Ein Computerspiel");
        Console.WriteLine("3. Ein Betriebssystem");
        Console.WriteLine("4. Ein Film ");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage 1: Wer hat im Jahr 2022 die Weltmeisterschaft in Fussball gewonnen?");
        Console.WriteLine("1. Argentinien");
        Console.WriteLine("2. Spanien");
        Console.WriteLine("3. Frankreich");
        Console.WriteLine("4. Brasilien");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage 1: Was ist die Hauptstadt der Schweiz?");
        Console.WriteLine("1. Zürich");
        Console.WriteLine("2. Bern");
        Console.WriteLine("3. Genf");
        Console.WriteLine("4. Aargau");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage 1: Wie lautet das chemische Symbol für Wasserstoff?");
        Console.WriteLine("1. C");
        Console.WriteLine("2. W");
        Console.WriteLine("3. O");
        Console.WriteLine("4. H");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage 1: Was ist: 45 + 28 * 2");
        Console.WriteLine("1. 101");
        Console.WriteLine("2. 100");
        Console.WriteLine("3. 146");
        Console.WriteLine("4. 118");
    }

    //Wir brauchen eine Bool Variable zum Prüfen ob die antwort valide ist. Und auch eine Variable für alle antworten.
    string answer = "";
    bool validAnswer1 = false;
    while (validAnswer1 == false)
    {
        //If - else schleife zum prüfen ob es korrekt ist. Zusammen mit eine While schleife damit es bei ungültige eingaben nochmals kommt.
        Console.WriteLine("Antworte von 1-4!");
        answer = Console.ReadLine();
        if (answer == "1" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "1" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "2" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "4" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "1" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer1 = true;

            // Die Lösungen nach der falsche Antwort
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Eine Programmiersprache");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Argentinien");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war die Nummer 2: Bern");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war die Nummer 4: H");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war die Nummer 1: 101");
            }

            // Lösung erklären.
            bool validExplanation1 = false;
            while (validExplanation1 == false)
            {
                if (theme == "1")
                {
                    Console.WriteLine();
                    Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                    string explanation = Console.ReadLine();
                    if (explanation == "ja")
                    {
                        Console.WriteLine();
                        Console.WriteLine("C# ist eine Programmiersprache, mit der man eigenen Code schreiben kann, um Programme zu erstellen.");
                        validExplanation1 = true;
                    }
                    else if (explanation == "nein")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Gut, dann machen wir weiter");
                        validExplanation1 = true;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                    }
                }
                else if (theme == "2")
                {
                    Console.WriteLine();
                    Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                    string explanation = Console.ReadLine();
                    if (explanation == "ja")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Argentinien hat im Jahr 2022 gegen Frankreich im Finale gespielt und gewonnen");
                        validExplanation1 = true;
                    }
                    else if (explanation == "nein")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Gut, dann machen wir weiter");
                        validExplanation1 = true;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Ungültige Antwort, versuche es erneut");
                    }
                }
                else if (theme == "3")
                {
                    Console.WriteLine();
                    Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                    string explanation = Console.ReadLine();
                    if (explanation == "ja")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Bern ist die Hauptstadt der Schweiz.");
                        validExplanation1 = true;
                    }
                    else if (explanation == "nein")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Gut, dann machen wir weiter");
                        validExplanation1 = true;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Ungültige Antwort, versuche es erneut");
                    }
                }
                else if (theme == "4")
                {
                    Console.WriteLine();
                    Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                    string explanation = Console.ReadLine();
                    if (explanation == "ja")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Das chemische Symbol für Wasserstoff ist H.");
                        validExplanation1 = true;
                    }
                    else if (explanation == "nein")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Gut, dann machen wir weiter");
                        validExplanation1 = true;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Ungültige Antwort, versuche es erneut");
                    }
                }
                else if (theme == "5")
                {
                    Console.WriteLine();
                    Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                    string explanation = Console.ReadLine();
                    if (explanation == "ja")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Du musst zuerst die 2 und 28 zusammen multiplizieren, und danach das Resultat mit 45 addieren. Das gibt 101.");
                        validExplanation1 = true;
                    }
                    else if (explanation == "nein")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Gut, dann machen wir weiter");
                        validExplanation1 = true;
                    }
                    else
                    {
                        Console.WriteLine();
                        Console.WriteLine("Ungültige Antwort, versuche es erneut");
                    }
                }
            }
        }
        //Frage Nummer 2
        Console.WriteLine();
        if (theme == "1")
        {
            Console.WriteLine("Frage Nummer 2: Was bedeutet die Abkürzung CPU?");
            Console.WriteLine("1. Central Processing Unit.");
            Console.WriteLine("2. Computer personal Unit");
            Console.WriteLine("3. Central Program User");
            Console.WriteLine("4. Central Processing User");
        }
        else if (theme == "2")
        {
            Console.WriteLine("Frage Nummer 2: Wie viele Spieler hat eine Fussballmannschaft normalerweise auf dem Platz?");
            Console.WriteLine("1. 9");
            Console.WriteLine("2. 10");
            Console.WriteLine("3. 12");
            Console.WriteLine("4. 11");
        }
        else if (theme == "3")
        {
            Console.WriteLine("Frage Nummer 2: Welcher ist der grösste Kontinent?");
            Console.WriteLine("1. Afrika");
            Console.WriteLine("2. Europa");
            Console.WriteLine("3. Asien");
            Console.WriteLine("4. Amerika");
        }
        else if (theme == "4")
        {
            Console.WriteLine("Frage Nummer 2: Wie lautet die chemische Formel für Wasser?");
            Console.WriteLine("1. C₂O");
            Console.WriteLine("2. CO₂");
            Console.WriteLine("3. O₂");
            Console.WriteLine("4. H₂O");
        }
        else if (theme == "5")
        {
            Console.WriteLine("Frage Nummer 2: Wie viel sind 20% von 150CHF?");
            Console.WriteLine("1. 3 CHF");
            Console.WriteLine("2. 30 CHF");
            Console.WriteLine("3. 15 CHF");
            Console.WriteLine("4. 50 CHF");
        }

        //Antwort von Frage Nummer 2 prüfen
        bool validAnswer2 = false;
        while (validAnswer2 == false)
        {
            //If - else schleife zum prüfen ob es korrekt ist. Zusammen mit eine While schleife damit es bei ungültige eingaben nochmals kommt.
            Console.WriteLine("Antworte von 1-4!");
            answer = Console.ReadLine();
            if (answer == "1" && theme == "1")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer2 = true;
            }
            else if (answer == "4" && theme == "2")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer2 = true;
            }
            else if (answer == "3" && theme == "3")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer2 = true;
            }
            else if (answer == "4" && theme == "4")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer2 = true;
            }
            else if (answer == "2" && theme == "5")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer2 = true;
            }
            else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
            {
                Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
                validAnswer2 = true;
                if (theme == "1")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 1: Central Processing Unit");
                }
                else if (theme == "2")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 4: 11");
                }
                else if (theme == "3")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 3: Asien");
                }
                else if (theme == "4")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 4: H₂O");
                }
                else if (theme == "5")
                {
                    Console.WriteLine("Die richtige Antwort war die Nummer 2: 30 CHF");
                }

                // Lösung erklären.
                bool validExplanation2 = false;
                while (validExplanation2 == false)
                {
                    if (theme == "1")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("CPU ist eine Abkürzung für Central Processing Unit. Er ist der Prozessor des Computers.");
                            validExplanation2 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation2 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                        }
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Eine Fussballmannschaft beginnt mit 11 Spielern auf dem Feld. Wenn Spieler rote Karten bekommen, werden es weniger.");
                            validExplanation2 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation2 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Asien ist grösser als Europa, Amerika und Afrika. Es besitzt auch einige der grössten Länder und dicht besiedelte Gebiete der Welt.");
                            validExplanation2 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation2 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Die chemische Formel für Wasser ist H₂O. Für Wasser braucht man Wasserstoff und Sauerstoff.");
                            validExplanation2 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation2 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Man kann hier die 150 durch 100 rechnen, und dann dieses Resultat mit 20 multiplizieren. Das ergibt 30.");
                            validExplanation2 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation2 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
            }
        }

        // Frage Nummer 3
        Console.WriteLine();
        if (theme == "1")
        {
            Console.WriteLine("Frage Nummer 3: Was ist eine Variable?");
            Console.WriteLine("1. Ein Speicherplatz für Daten");
            Console.WriteLine("2. Ein Computerbildschirm");
            Console.WriteLine("3. Ein Internetbrowser");
            Console.WriteLine("4. Eine Schleife");
        }
        else if (theme == "2")
        {
            Console.WriteLine("Frage Nummer 3: Wie lange dauert ein normales Fussballspiel ohne Nachspielzeit?");
            Console.WriteLine("1. 80 Minuten");
            Console.WriteLine("2. 90 Minuten");
            Console.WriteLine("3. 100 Minuten");
            Console.WriteLine("4. 45 Minuten");
        }
        else if (theme == "3")
        {
            Console.WriteLine("Frage Nummer 3: Welcher ist der längste Fluss der Welt?");
            Console.WriteLine("1. Nil");
            Console.WriteLine("2. Rhein");
            Console.WriteLine("3. Themse");
            Console.WriteLine("4. Reus");
        }
        else if (theme == "4")
        {
            Console.WriteLine("Frage Nummer 3: Wie viele Protonen hat ein Wasserstoffatom?");
            Console.WriteLine("1. 1");
            Console.WriteLine("2. 2");
            Console.WriteLine("3. 3");
            Console.WriteLine("4. keine");
        }
        else if (theme == "5")
        {
            Console.WriteLine("Frage Nummer 3: Rechne: 1/3 + 1/4");
            Console.WriteLine("1. 0.7");
            Console.WriteLine("2. 7/12");
            Console.WriteLine("3. 2/7");
            Console.WriteLine("4. 2/3");
        }


        //Antwort von Frage Nummer 3 prüfen
        bool validAnswer3 = false;
        while (validAnswer3 == false)
        {
            //If - else schleife zum prüfen ob es korrekt ist. Zusammen mit eine While schleife damit es bei ungültige eingaben nochmals kommt.
            Console.WriteLine("Antworte von 1-4!");
            answer = Console.ReadLine();
            if (answer == "1" && theme == "1")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer3 = true;
            }
            else if (answer == "2" && theme == "2")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer3 = true;
            }
            else if (answer == "1" && theme == "3")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer3 = true;
            }
            else if (answer == "1" && theme == "4")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer3 = true;
            }
            else if (answer == "2" && theme == "5")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer3 = true;
            }
            else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
            {
                Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
                validAnswer3 = true;
                if (theme == "1")
                {
                    Console.WriteLine("Die richtige Antwort war die Nummer 1: Ein Speicherplatz für Daten.");
                }
                else if (theme == "2")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 2: 90 Minuten.");
                }
                else if (theme == "3")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 1: Nil");
                }
                else if (theme == "4")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 1: 1 Wasserstoffatom");
                }
                else if (theme == "5")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 2: 7/12");
                }

                // Lösung erklären.
                bool validExplanation3 = false;
                while (validExplanation3 == false)
                {
                    if (theme == "1")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Stell dir eine Variable als ein Container vor, in dem du etwas reinmachen kannst. Die Daten müssen aber zum Thema passen (string, int, double, bool).");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                        }
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ein normales Fussballspiel dauert 90 Minuten. Es besteht aus zwei Halbzeiten mit jeweils 45 Minuten und einer Pause dazwischen.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Der Nil ist einer der längsten Flüsse der Welt und etwa 6'650 Kilometer lang.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Im Periodensystem kann man sehen, dass ein Wasserstoffatom ein Proton und ein Elektron hat.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Um 1/3 mit 1/4 addieren zu können, muss man zuerst beide Nenner auf eine Zahl bringen. Das ist dann 4/12 + 3/12 = 7/12 ");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
            }
        }

        // Frage Nummer 4
        Console.WriteLine();
        if (theme == "1")
        {
            Console.WriteLine("Frage Nummer 4: Was bedeutet HTML?");
            Console.WriteLine("1. Hyper Tool Metal Language");
            Console.WriteLine("2. High Technology Machine Language");
            Console.WriteLine("3. Home Tool Management Language");
            Console.WriteLine("4. HyperText Markup Language");
        }
        else if (theme == "2")
        {
            Console.WriteLine("Frage Nummer 4: Wie nennt man drei Tore eines Spielers in einem Spiel?");
            Console.WriteLine("1.  Hattrick");
            Console.WriteLine("2. Triple Pass");
            Console.WriteLine("3. Supergoal");
            Console.WriteLine("4. Foottrick");
        }
        else if (theme == "3")
        {
            Console.WriteLine("Frage Nummer 4: Wie viele Kontinente gibt es im üblichen Kontinente-Modell?");
            Console.WriteLine("1. fünf");
            Console.WriteLine("2. sechs");
            Console.WriteLine("3. sieben");
            Console.WriteLine("4. acht");
        }
        else if (theme == "4")
        {
            Console.WriteLine("Frage Nummer 4: Welches Gas brauchen Menschen zum Atmen?");
            Console.WriteLine("1. Stickstoff");
            Console.WriteLine("2. Sauerstoff");
            Console.WriteLine("3. Helium");
            Console.WriteLine("4. Wasserdampf");
        }
        else if (theme == "5")
        {
            Console.WriteLine("Frage Nummer 4: Löse nach x auf: 3x + 5 = 20");
            Console.WriteLine("1. 20");
            Console.WriteLine("2. 3");
            Console.WriteLine("3. 15");
            Console.WriteLine("4. 5");
        }

        //Antwort von Frage Nummer 4 prüfen
        bool validAnswer4 = false;
        while (validAnswer4 == false)
        {
            //If - else schleife zum prüfen ob es korrekt ist. Zusammen mit eine While schleife damit es bei ungültige eingaben nochmals kommt.
            Console.WriteLine("Antworte von 1-4!");
            answer = Console.ReadLine();
            if (answer == "4" && theme == "1")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer4 = true;
            }
            else if (answer == "1" && theme == "2")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer4 = true;
            }
            else if (answer == "3" && theme == "3")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer4 = true;
            }
            else if (answer == "2" && theme == "4")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer4 = true;
            }
            else if (answer == "4" && theme == "5")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer4 = true;
            }
            else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
            {
                Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
                validAnswer4 = true;

                if (theme == "1")
                {
                    Console.WriteLine("Die richtige Antwort war die Nummer 4: HyperText Markup Language");
                }
                else if (theme == "2")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 1: Hattrick");
                }
                else if (theme == "3")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 3: Sieben");
                }
                else if (theme == "4")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 2: Sauerstoff");
                }
                else if (theme == "5")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 4: 5");
                }

                // Lösung erklären.
                bool validExplanation4 = false;
                while (validExplanation4 == false)
                {
                    if (theme == "1")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("HTML ist eine Abkürzung für HyperText Markup Language.");
                            validExplanation4 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation4 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                        }
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Wenn ein Spieler in einem Fussballspiel 3 Tore schiesst, nennt man das ein Hattrick");
                            validExplanation4 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation4 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Im üblichen Kontinente-Modell sind sieben Kontinente abgebildet.");
                            validExplanation4 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation4 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Unsere Lungen brauchen Sauerstoff zum Atmen. Sauerstoff ist ein Gas, das in der Luft vorkommt.");
                            validExplanation4 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation4 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Zuerst ziehst du die 5 von der linken Seite ab. Danach hast du 3x = 15. Jetzt musst du durch 3 teilen. Das ergibt x = 5.");
                            validExplanation4 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation4 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
            }
        }

        // Frage Nummer 5
        Console.WriteLine();
        if (theme == "1")
        {
            Console.WriteLine("Frage Nummer 5: Was macht eine Schleife in der Programmierung?");
            Console.WriteLine("1. Sie löscht das Programm");
            Console.WriteLine("2. Sie wiederholt Anweisungen");
            Console.WriteLine("3. Sie startet den Computer neu");
            Console.WriteLine("4. Sie geben dir einen Virus");
        }
        else if (theme == "2")
        {
            Console.WriteLine("Frage Nummer 5: Welche Karte bedeutet, dass ein Spieler vom Platz muss?");
            Console.WriteLine("1.  Gelbe Karte");
            Console.WriteLine("2. Grüne Karte");
            Console.WriteLine("3. Rote Karte");
            Console.WriteLine("4. Weisse Karte");
        }
        else if (theme == "3")
        {
            Console.WriteLine("Frage Nummer 5: Welches Land hat die Form eines Stiefels?");
            Console.WriteLine("1. Spanien");
            Console.WriteLine("2. Frankreich");
            Console.WriteLine("3. Portugal");
            Console.WriteLine("4. Italien");
        }
        else if (theme == "4")
        {
            Console.WriteLine("Frage Nummer 5: Wie lautet das chemische Symbol für Gold?");
            Console.WriteLine("1. Go");
            Console.WriteLine("2. Gd");
            Console.WriteLine("3. Au");
            Console.WriteLine("4. Ac");
        }
        else if (theme == "5")
        {
            Console.WriteLine("Frage Nummer 5: Ein Rechteck ist 8cm lang und 5cm breit. Wie gross ist die Fläche?");
            Console.WriteLine("1. 40cm²");
            Console.WriteLine("2. 40cm");
            Console.WriteLine("3. 40cm³");
            Console.WriteLine("4. 40m");
        }

        //Antwort von Frage Nummer 5 prüfen
        bool validAnswer5 = false;
        while (validAnswer5 == false)
        {
            //If - else schleife zum prüfen ob es korrekt ist. Zusammen mit eine While schleife damit es bei ungültige eingaben nochmals kommt.
            Console.WriteLine("Antworte von 1-4!");
            answer = Console.ReadLine();
            if (answer == "2" && theme == "1")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer5 = true;
            }
            else if (answer == "3" && theme == "2")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer5 = true;
            }
            else if (answer == "4" && theme == "3")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer5 = true;
            }
            else if (answer == "3" && theme == "4")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer5 = true;
            }
            else if (answer == "1" && theme == "5")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer5 = true;
            }
            else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
            {
                Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
                validAnswer5 = true;

                if (theme == "1")
                {
                    Console.WriteLine("Die richtige Antwort war die Nummer 2: Sie wiederholt Anweisungen");
                }
                else if (theme == "2")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 3: Rote Karte");
                }
                else if (theme == "3")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 4: Italien");
                }
                else if (theme == "4")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 3: Au");
                }
                else if (theme == "5")
                {
                    Console.WriteLine("Die richtige Antwort ist die Nummer 1: 40cm");
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
                }

                // Lösung erklären.
                bool validExplanation3 = false;
                while (validExplanation3 == false)
                {
                    if (theme == "1")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Eine Schleife im Code wiederholt Anweisungen immer wieder, je nachdem, wie du sie programmiert hast.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                        }
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Die einzigen 2 Karten die einen Spieler rausschicken, sind die rote und die blaue Karte.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Wenn du in einer Weltkarte nach Italien suchst, dann kannst du erkennen, dass es wie einen Stiefel geformt ist.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Das chemische Symbol ist (Au), da es vom Wort (Aurum) im Lateinischen abgekürzt wurde.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Du multiplizierst die Länge mit der Breite um die Fläche zu bekommen. (8 * 5 = 40)");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                }
            }
        }

        // Frage Nummer 6 (Mehrere Antworten)
        Console.WriteLine();
        if (theme == "1")
        {
            Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Programmiersprachen gibt es?");
            Console.WriteLine("1. C#");
            Console.WriteLine("2. Python");
            Console.WriteLine("3. HTML");
            Console.WriteLine("4. Windows");
        }
        else if (theme == "2")
        {
            Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Positionen gibt es im Fussball?");
            Console.WriteLine("1. Torwart");
            Console.WriteLine("2. Schiedsrichter");
            Console.WriteLine("3. Stürmer");
            Console.WriteLine("4. Verteidiger");
        }
        else if (theme == "3")
        {
            Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Länder liegen in Europa?");
            Console.WriteLine("1. Japan");
            Console.WriteLine("2. Türkei");
            Console.WriteLine("3. Portugal");
            Console.WriteLine("4. Italien");
        }
        else if (theme == "4")
        {
            Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Stoffe sind chemische Elemente?");
            Console.WriteLine("1. Sauerstoff");
            Console.WriteLine("2. Wasser");
            Console.WriteLine("3. Luft");
            Console.WriteLine("4. Gold");
        }
        else if (theme == "5")
        {
            Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Zahlen sind gerade?");
            Console.WriteLine("1. 2²");
            Console.WriteLine("2. 10");
            Console.WriteLine("3. 9");
            Console.WriteLine("4. 4");
        }

        //Antwort von Frage Nummer 6 prüfen
        bool validAnswer6 = false;
        while (validAnswer6 == false)
        {
            //If - else schleife zum prüfen ob es korrekt ist. Zusammen mit eine While schleife damit es bei ungültige eingaben nochmals kommt.
            Console.WriteLine("Antworte von 1-4!");
            answer = Console.ReadLine();
            if (answer == "1,2" && theme == "1")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer6 = true;
            }
            else if (answer == "1,3,4" && theme == "2")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer6 = true;
            }
            else if (answer == "3,4" && theme == "3")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer6 = true;
            }
            else if (answer == "1,4" && theme == "4")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer6 = true;
            }
            else if (answer == "1,2,4" && theme == "5")
            {
                Console.WriteLine("Korrekt! Yuhuu!");
                points++;
                validAnswer6 = true;
            }
            else
            {
                Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal. Schaue ob deine Antwort oder deine Eingabe nicht richtig ist!");
                validAnswer6 = true;

                if (theme == "1")
                {
                    Console.WriteLine("Die richtige Antwort waren die Nummern 1, 2 und 3");
                }
                else if (theme == "2")
                {
                    Console.WriteLine("Die richtige Antwort waren die Nummern 1, 3 und 4");
                }
                else if (theme == "3")
                {
                    Console.WriteLine("Die richtige Antwort waren Nummern 3 und 4");
                }
                else if (theme == "4")
                {
                    Console.WriteLine("Die richtige Antwort waren Nummern 1 und 4");
                }
                else if (theme == "5")
                {
                    Console.WriteLine("Die richtige Antwort waren die Nummern 1, 2 und 4");
                }

                // Lösung erklären.
                bool validExplanation3 = false;
                while (validExplanation3 == false)
                {
                    if (theme == "1")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("HTML und Windows sind beide keine Programmiersprachen.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                        }
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Der Schiedsrichter ist keine Position im Team. Er darf keinen Kontakt mit dem Ball machen.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Japan und die Türkei liegen beide im Kontinent Asien.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Luft und Wasser sind keine Elemente. Luft ist ein Gemisch und Wasser ist eine chemische Verbindung.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine();
                        Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                        string explanation = Console.ReadLine();
                        if (explanation == "ja")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Die Nummer 9 ist nicht durch 2 teilbar.");
                            validExplanation3 = true;
                        }
                        else if (explanation == "nein")
                        {
                            Console.WriteLine();
                            Console.WriteLine("Gut, dann machen wir weiter");
                            validExplanation3 = true;
                        }
                        else
                        {
                            Console.WriteLine();
                            Console.WriteLine("Ungültige Antwort, versuche es erneut");
                        }
                    }
                }
            }
        }
    }
}
else if (difficulty == "2")
{
    while (valid == false)
    {
        Console.WriteLine("Wähle etwas aus! (1-5)");
        theme = Console.ReadLine();
        //Damit die Auswahl der Themen nicht nur die Nummer sagt sondern der Name, erstelle ich dafür eine If-Schleife.
        if (theme == "1")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Informatik entschieden. Na dann hoffe ich das du deine Module gut bearbeitest hast. Viel Erfolg!");
        }
        else if (theme == "2")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Fussball entschieden. Na dann bist du ja sportlich unterwegs. Viel Erfolg!");
        }
        else if (theme == "3")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Geografie entschieden. Ich hoffe du weisst viel über unsere Welt. Viel erfolg!");
        }
        else if (theme == "4")
        {
            valid = true;
            Console.WriteLine($"Du hast dich für Chemie entschieden. Ich finde dieses Thema sehr kompliziert. Viel erfolg!");
        }
        else if (theme == "5")
        {
            valid = true;
            Console.WriteLine("Du hast dich für Mathematik entschieden. Viel Spass beim Rechnen!");
        }
        else
        {
            Console.WriteLine("Ungültige Eingabe.    Versuche es bitte neu.");
        }
    }

    //Erste Quizfrage Programmieren
    Console.WriteLine();

    // durch diese If schleife, kann man die frage am gewählten Thema anpassen.
    if (theme == "1")
    {
        Console.WriteLine("Frage 1: Welche Aufgabe hat ein DNS-Server?");
        Console.WriteLine("1. IP-Adressen vergeben");
        Console.WriteLine("2. Domainnamen in IP-Adressen übersetzen");
        Console.WriteLine("3. Dateien speichern");
        Console.WriteLine("4. Viren entfernen");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage 1: Welche Nation gewann die Fussball-Weltmeisterschaft 2014?");
        Console.WriteLine("1. Argentinien");
        Console.WriteLine("2. Brasilien");
        Console.WriteLine("3. Deutschland");
        Console.WriteLine("4. Spanien");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage 1: Welcher Fluss fliesst durch Wien, Bratislava, Budapest und Belgrad?");
        Console.WriteLine("1. Rhein");
        Console.WriteLine("2. Donau");
        Console.WriteLine("3. Seine");
        Console.WriteLine("4. Themse");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage 1: Welches chemische Symbol steht für Natrium?");
        Console.WriteLine("1. N");
        Console.WriteLine("2. Na");
        Console.WriteLine("3. Ni");
        Console.WriteLine("4. Ne");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage 1: Wie viel sind 15 % von 240?");
        Console.WriteLine("1. 24");
        Console.WriteLine("2. 30");
        Console.WriteLine("3. 36");
        Console.WriteLine("4. 40");
    }

    //Wir brauchen eine Bool Variable zum Prüfen ob die Antwort valide ist.
    string answer = "";

    // Antwort von Frage Nummer 1 prüfen
    bool validAnswer1 = false;
    while (validAnswer1 == false)
    {
        Console.WriteLine("Antworte von 1-4!");
        answer = Console.ReadLine();
        if (answer == "2" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "3" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "2" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "2" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "3" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer1 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer1 = true;
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: Domainnamen in IP-Adressen übersetzen.");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: Deutschland.");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: Donau.");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: Na (Natrium).");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: 36.");
            }
            bool validExplanation1 = false;
            while (validExplanation1 == false)
            {
                Console.WriteLine();
                Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                string explanation = Console.ReadLine();
                if (explanation == "ja")
                {
                    if (theme == "1")
                    {
                        Console.WriteLine("Ein DNS-Server übersetzt Domainnamen wie beispiel.ch in IP-Adressen. So kann dein Computer den richtigen Server finden.");
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine("Deutschland gewann die Weltmeisterschaft 2014. Im Finale besiegte Deutschland Argentinien mit 1:0.");
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine("Die Donau fliesst durch Wien, Bratislava, Budapest und Belgrad.");
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine("Na ist das chemische Symbol für Natrium. Chemische Elemente haben jeweils ein eigenes Symbol.");
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine("15 % von 240 rechnet man so: 240 geteilt durch 100 und mal 15. Das ergibt 36.");
                    }
                    validExplanation1 = true;
                }
                else if (explanation == "nein")
                {
                    Console.WriteLine("Gut, dann machen wir weiter");
                    validExplanation1 = true;
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                }
            }
        }
        else
        {
            Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
        }
    }

    //Frage Nummer 2
    Console.WriteLine();
    if (theme == "1")
    {
        Console.WriteLine("Frage Nummer 2: Was ist die Aufgabe eines DHCP-Servers?");
        Console.WriteLine("1. Automatisch IP-Adressen an Geräte vergeben.");
        Console.WriteLine("2. Webseiten erstellen.");
        Console.WriteLine("3. Daten verschlüsseln.");
        Console.WriteLine("4. Passwörter speichern.");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage Nummer 2: Was bedeutet ein Hattrick im Fussball?");
        Console.WriteLine("1. Drei Tore eines Spielers in einem Spiel");
        Console.WriteLine("2. Drei gelbe Karten in einem Spiel");
        Console.WriteLine("3. Drei gewonnene Zweikämpfe");
        Console.WriteLine("4. Drei ausgeführte Eckbälle");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage Nummer 2: Welches ist das flächenmässig grösste Land der Erde?");
        Console.WriteLine("1. Kanada");
        Console.WriteLine("2. China");
        Console.WriteLine("3. Russland");
        Console.WriteLine("4. USA");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage Nummer 2: Wie nennt man den Übergang eines Stoffes vom flüssigen in den gasförmigen Zustand?");
        Console.WriteLine("1. Kondensation");
        Console.WriteLine("2. Erstarren");
        Console.WriteLine("3. Verdampfen");
        Console.WriteLine("4. Schmelzen");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage Nummer 2: Welche Lösung hat die Gleichung (3x+7=22)?");
        Console.WriteLine("1. 3");
        Console.WriteLine("2. 5");
        Console.WriteLine("3. 7");
        Console.WriteLine("4. 9");
    }

    // Antwort von Frage Nummer 2 prüfen
    bool validAnswer2 = false;
    while (validAnswer2 == false)
    {
        Console.WriteLine("Antworte von 1-4!");
        answer = Console.ReadLine();
        if (answer == "1" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer2 = true;
        }
        else if (answer == "1" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer2 = true;
        }
        else if (answer == "3" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer2 = true;
        }
        else if (answer == "3" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer2 = true;
        }
        else if (answer == "2" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer2 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer2 = true;
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Automatisch IP-Adressen an Geräte vergeben.");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Drei Tore eines Spielers in einem Spiel.");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: Russland.");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: Verdampfen.");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: 5.");
            }
            bool validExplanation2 = false;
            while (validExplanation2 == false)
            {
                Console.WriteLine();
                Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                string explanation = Console.ReadLine();
                if (explanation == "ja")
                {
                    if (theme == "1")
                    {
                        Console.WriteLine("Ein DHCP-Server verteilt automatisch IP-Adressen an Geräte in einem Netzwerk.");
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine("Ein Hattrick bedeutet, dass ein Spieler in einem Fussballspiel drei Tore erzielt.");
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine("Russland ist das flächenmässig grösste Land der Erde. Es erstreckt sich über Europa und Asien.");
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine("Beim Verdampfen wird ein Stoff von flüssig zu gasförmig. Ein Beispiel ist Wasser, das zu Wasserdampf wird.");
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine("Zuerst rechnet man 22 minus 7. Das ergibt 15. Danach teilt man 15 durch 3. Somit ist x = 5.");
                    }
                    validExplanation2 = true;
                }
                else if (explanation == "nein")
                {
                    Console.WriteLine("Gut, dann machen wir weiter");
                    validExplanation2 = true;
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                }
            }
        }
        else
        {
            Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
        }
    }

    // Frage Nummer 3
    Console.WriteLine();
    if (theme == "1")
    {
        Console.WriteLine("Frage Nummer 3: Was ist eine Variable?");
        Console.WriteLine("1. Ein Speicherplatz für Daten");
        Console.WriteLine("2. Ein Computerbildschirm");
        Console.WriteLine("3. Ein Internetbrowser");
        Console.WriteLine("4. Eine Schleife");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage Nummer 3: Wie lange dauert ein normales Fussballspiel ohne Nachspielzeit?");
        Console.WriteLine("1. 80 Minuten");
        Console.WriteLine("2. 90 Minuten");
        Console.WriteLine("3. 100 Minuten");
        Console.WriteLine("4. 45 Minuten");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage Nummer 3: Welcher ist der längste Fluss der Welt?");
        Console.WriteLine("1. Nil");
        Console.WriteLine("2. Rhein");
        Console.WriteLine("3. Themse");
        Console.WriteLine("4. Reus");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage Nummer 3: Wie viele Protonen hat ein Wasserstoffatom?");
        Console.WriteLine("1. 1");
        Console.WriteLine("2. 2");
        Console.WriteLine("3. 3");
        Console.WriteLine("4. keine");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage Nummer 3: Rechne: 1/3 + 1/4");
        Console.WriteLine("1. 7/12");
        Console.WriteLine("2. 3/4");
        Console.WriteLine("3. 2/7");
        Console.WriteLine("4. 2/3");
    }


    // Antwort von Frage Nummer 3 prüfen
    bool validAnswer3 = false;
    while (validAnswer3 == false)
    {
        Console.WriteLine("Antworte von 1-4!");
        answer = Console.ReadLine();
        if (answer == "1" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer3 = true;
        }
        else if (answer == "2" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer3 = true;
        }
        else if (answer == "1" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer3 = true;
        }
        else if (answer == "1" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer3 = true;
        }
        else if (answer == "1" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer3 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer3 = true;
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Ein Speicherplatz für Daten.");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: 90 Minuten.");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Nil.");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: 1 Proton.");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: 7/12.");
            }
            bool validExplanation3 = false;
            while (validExplanation3 == false)
            {
                Console.WriteLine();
                Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                string explanation = Console.ReadLine();
                if (explanation == "ja")
                {
                    if (theme == "1")
                    {
                        Console.WriteLine("Eine Variable ist ein Speicherplatz im Programm. Darin kann man Werte wie Zahlen oder Texte speichern.");
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine("Ein normales Fussballspiel dauert 90 Minuten. Es besteht aus zwei Halbzeiten mit je 45 Minuten.");
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine("Der Nil wird oft als längster Fluss der Welt bezeichnet. Er fliesst durch Nordostafrika.");
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine("Ein Wasserstoffatom hat ein Proton im Atomkern. Die Anzahl der Protonen bestimmt das chemische Element.");
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine("Man braucht einen gemeinsamen Nenner: 1/3 = 4/12 und 1/4 = 3/12. Zusammen ergibt das 7/12.");
                    }
                    validExplanation3 = true;
                }
                else if (explanation == "nein")
                {
                    Console.WriteLine("Gut, dann machen wir weiter");
                    validExplanation3 = true;
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                }
            }
        }
        else
        {
            Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
        }
    }

    // Frage Nummer 4
    Console.WriteLine();
    if (theme == "1")
    {
        Console.WriteLine("Frage Nummer 4: Was bedeutet HTML?");
        Console.WriteLine("1. Hyper Tool Metal Language");
        Console.WriteLine("2. High Technology Machine Language");
        Console.WriteLine("3. Home Tool Management Language");
        Console.WriteLine("4. HyperText Markup Language");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage Nummer 4: Wie nennt man drei Tore eines Spielers in einem Spiel?");
        Console.WriteLine("1.  Hattrick");
        Console.WriteLine("2. Triple Pass");
        Console.WriteLine("3. Supergoal");
        Console.WriteLine("4. Foottrick");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage Nummer 4: Wie viele Kontinente gibt es im üblichen Kontinente-Modell?");
        Console.WriteLine("1. fünf");
        Console.WriteLine("2. sechs");
        Console.WriteLine("3. sieben");
        Console.WriteLine("4. acht");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage Nummer 4: Welches Gas brauchen Menschen zum Atmen?");
        Console.WriteLine("1. Stickstoff");
        Console.WriteLine("2. Sauerstoff");
        Console.WriteLine("3. Helium");
        Console.WriteLine("4. Wasserdampf");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage Nummer 4: Löse nach x auf: 3x + 5 = 20");
        Console.WriteLine("1. 20");
        Console.WriteLine("2. 3");
        Console.WriteLine("3. 15");
        Console.WriteLine("4. 5");
    }

    // Antwort von Frage Nummer 4 prüfen
    bool validAnswer4 = false;
    while (validAnswer4 == false)
    {
        Console.WriteLine("Antworte von 1-4!");
        answer = Console.ReadLine();
        if (answer == "4" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer4 = true;
        }
        else if (answer == "1" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer4 = true;
        }
        else if (answer == "3" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer4 = true;
        }
        else if (answer == "2" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer4 = true;
        }
        else if (answer == "4" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer4 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer4 = true;
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 4: HyperText Markup Language.");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: Hattrick.");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: Sieben.");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: Sauerstoff.");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 4: 5.");
            }
            bool validExplanation4 = false;
            while (validExplanation4 == false)
            {
                Console.WriteLine();
                Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                string explanation = Console.ReadLine();
                if (explanation == "ja")
                {
                    if (theme == "1")
                    {
                        Console.WriteLine("HTML bedeutet HyperText Markup Language. Mit HTML wird die Struktur einer Webseite beschrieben.");
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine("Drei Tore eines Spielers in einem Spiel nennt man Hattrick.");
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine("Im üblichen Kontinente-Modell zählt man sieben Kontinente: Afrika, Antarktika, Asien, Europa, Nordamerika, Südamerika und Australien/Ozeanien.");
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine("Menschen benötigen Sauerstoff für die Zellatmung. Dabei gewinnen die Zellen Energie aus Nährstoffen.");
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine("Man zieht zuerst 5 von beiden Seiten ab: 3x = 15. Danach teilt man durch 3. Das Ergebnis ist x = 5.");
                    }
                    validExplanation4 = true;
                }
                else if (explanation == "nein")
                {
                    Console.WriteLine("Gut, dann machen wir weiter");
                    validExplanation4 = true;
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                }
            }
        }
        else
        {
            Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
        }
    }

    // Frage Nummer 5
    Console.WriteLine();
    if (theme == "1")
    {
        Console.WriteLine("Frage Nummer 5: Was macht eine Schleife in der Programmierung?");
        Console.WriteLine("1. Sie löscht das Programm");
        Console.WriteLine("2. Sie wiederholt Anweisungen");
        Console.WriteLine("3. Sie startet den Computer neu");
        Console.WriteLine("4. Sie geben dir einen Virus");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage Nummer 5: Welche Karte bedeutet, dass ein Spieler vom Platz muss?");
        Console.WriteLine("1.  Gelbe Karte");
        Console.WriteLine("2. Grüne Karte");
        Console.WriteLine("3. Rote Karte");
        Console.WriteLine("4. Weisse Karte");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage Nummer 5: Welches Land hat die Form eines Stiefels?");
        Console.WriteLine("1. Spanien");
        Console.WriteLine("2. Frankreich");
        Console.WriteLine("3. Portugal");
        Console.WriteLine("4. Italien");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage Nummer 5: Wie lautet das chemische Symbol für Gold?");
        Console.WriteLine("1. Go");
        Console.WriteLine("2. Gd");
        Console.WriteLine("3. Au");
        Console.WriteLine("4. Ac");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage Nummer 5: Ein Rechteck ist 8cm lang und 5cm breit. Wie gross ist die Fläche?");
        Console.WriteLine("1. 40cm²");
        Console.WriteLine("2. 40cm");
        Console.WriteLine("3. 40cm³");
        Console.WriteLine("4. 40m");
    }

    // Antwort von Frage Nummer 5 prüfen
    bool validAnswer5 = false;
    while (validAnswer5 == false)
    {
        Console.WriteLine("Antworte von 1-4!");
        answer = Console.ReadLine();
        if (answer == "2" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer5 = true;
        }
        else if (answer == "3" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer5 = true;
        }
        else if (answer == "4" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer5 = true;
        }
        else if (answer == "3" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer5 = true;
        }
        else if (answer == "1" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer5 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer5 = true;
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 2: Sie wiederholt Anweisungen.");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: Rote Karte.");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 4: Italien.");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 3: Au (Gold).");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war Nummer 1: 40 cm².");
            }
            bool validExplanation5 = false;
            while (validExplanation5 == false)
            {
                Console.WriteLine();
                Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                string explanation = Console.ReadLine();
                if (explanation == "ja")
                {
                    if (theme == "1")
                    {
                        Console.WriteLine("Eine Schleife wiederholt bestimmte Anweisungen. Das ist nützlich, wenn ein Programm etwas mehrmals ausführen soll.");
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine("Die rote Karte bedeutet, dass ein Spieler vom Platz gestellt wird und nicht weiterspielen darf.");
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine("Italien wird oft als stiefelförmig beschrieben. Das erkennt man gut auf einer Karte Europas.");
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine("Das Symbol Au steht für Gold. Es stammt vom lateinischen Namen Aurum.");
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine("Die Fläche eines Rechtecks berechnet man mit Länge mal Breite. 8 cm mal 5 cm ergibt 40 cm².");
                    }
                    validExplanation5 = true;
                }
                else if (explanation == "nein")
                {
                    Console.WriteLine("Gut, dann machen wir weiter");
                    validExplanation5 = true;
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                }
            }
        }
        else
        {
            Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
        }
    }

    // Frage Nummer 6 (Mehrere Antworten)
    Console.WriteLine();
    if (theme == "1")
    {
        Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Programmiersprachen gibt es?");
        Console.WriteLine("1. C#");
        Console.WriteLine("2. Python");
        Console.WriteLine("3. HTML");
        Console.WriteLine("4. Windows");
    }
    else if (theme == "2")
    {
        Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Positionen gibt es im Fussball?");
        Console.WriteLine("1. Torwart");
        Console.WriteLine("2. Schiedsrichter");
        Console.WriteLine("3. Stürmer");
        Console.WriteLine("4. Verteidiger");
    }
    else if (theme == "3")
    {
        Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Länder liegen vollständig in Europa?");
        Console.WriteLine("1. Japan");
        Console.WriteLine("2. Türkei");
        Console.WriteLine("3. Portugal");
        Console.WriteLine("4. Italien");
    }
    else if (theme == "4")
    {
        Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Stoffe sind chemische Elemente?");
        Console.WriteLine("1. Sauerstoff");
        Console.WriteLine("2. Wasser");
        Console.WriteLine("3. Luft");
        Console.WriteLine("4. Gold");
    }
    else if (theme == "5")
    {
        Console.WriteLine("Frage Nummer 6 (Mehrere Antworten Bsp: 1,2): Welche Zahlen sind gerade?");
        Console.WriteLine("1. 2²");
        Console.WriteLine("2. 10");
        Console.WriteLine("3. 9");
        Console.WriteLine("4. 4");
    }

    // Antwort von Frage Nummer 6 prüfen
    bool validAnswer6 = false;
    while (validAnswer6 == false)
    {
        Console.WriteLine("Antworte mit den Nummern, getrennt durch Kommas (z.B. 1,2)!");
        answer = Console.ReadLine();
        if (answer == "1,2" && theme == "1")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer6 = true;
        }
        else if (answer == "1,3,4" && theme == "2")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer6 = true;
        }
        else if (answer == "3,4" && theme == "3")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer6 = true;
        }
        else if (answer == "1,4" && theme == "4")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer6 = true;
        }
        else if (answer == "1,2,4" && theme == "5")
        {
            Console.WriteLine("Korrekt! Yuhuu!");
            points++;
            validAnswer6 = true;
        }
        else if (answer == "1" || answer == "2" || answer == "3" || answer == "4" ||
                 answer == "1,2" || answer == "1,3" || answer == "1,4" || answer == "2,3" ||
                 answer == "2,4" || answer == "3,4" || answer == "1,2,3" || answer == "1,2,4" ||
                 answer == "1,3,4" || answer == "2,3,4" || answer == "1,2,3,4")
        {
            Console.WriteLine("Leider falsch! Versuche es beim nächsten Mal.");
            validAnswer6 = true;
            if (theme == "1")
            {
                Console.WriteLine("Die richtige Antwort war: Nummern 1 und 2 (C# und Python).");
            }
            else if (theme == "2")
            {
                Console.WriteLine("Die richtige Antwort war: Nummern 1, 3 und 4 (Torwart, Stürmer und Verteidiger).");
            }
            else if (theme == "3")
            {
                Console.WriteLine("Die richtige Antwort war: Nummern 3 und 4 (Portugal und Italien).");
            }
            else if (theme == "4")
            {
                Console.WriteLine("Die richtige Antwort war: Nummern 1 und 4 (Sauerstoff und Gold).");
            }
            else if (theme == "5")
            {
                Console.WriteLine("Die richtige Antwort war: Nummern 1, 2 und 4 (4, 10 und 4).");
            }
            bool validExplanation6 = false;
            while (validExplanation6 == false)
            {
                Console.WriteLine();
                Console.WriteLine("Willst du eine Erklärung dafür? (ja/nein)");
                string explanation = Console.ReadLine();
                if (explanation == "ja")
                {
                    if (theme == "1")
                    {
                        Console.WriteLine("C# und Python sind Programmiersprachen. HTML ist eine Auszeichnungssprache und Windows ist ein Betriebssystem.");
                    }
                    else if (theme == "2")
                    {
                        Console.WriteLine("Torwart, Stürmer und Verteidiger sind Spielerpositionen. Der Schiedsrichter leitet das Spiel und ist keine Spielerposition.");
                    }
                    else if (theme == "3")
                    {
                        Console.WriteLine("Portugal und Italien liegen vollständig in Europa. Japan liegt in Asien. Die Türkei liegt teilweise in Europa und teilweise in Asien.");
                    }
                    else if (theme == "4")
                    {
                        Console.WriteLine("Sauerstoff und Gold sind chemische Elemente. Wasser ist eine Verbindung und Luft ist ein Gemisch aus verschiedenen Gasen.");
                    }
                    else if (theme == "5")
                    {
                        Console.WriteLine("2² ist 4, 10 ist gerade und 4 ist ebenfalls gerade. 9 ist ungerade.");
                    }
                    validExplanation6 = true;
                }
                else if (explanation == "nein")
                {
                    Console.WriteLine("Gut, dann machen wir weiter");
                    validExplanation6 = true;
                }
                else
                {
                    Console.WriteLine("Ungültige Antwort, versuche es erneut.");
                }
            }
        }
        else
        {
            Console.WriteLine("Ungültige Antwort, versuche es nochmals.");
        }
    }
}
else
{
    Console.WriteLine("Ungültige Eingabe. Versuche es erneut.");
}

    //erzielte Punkte ausgeben.
    Console.WriteLine();
    Console.WriteLine("=====================");
    Console.WriteLine($"Dein Punktestand:");
    Console.WriteLine($"Punkte: {points}");
    Console.WriteLine("=====================");
    //Nachricht nach der Analyse der Punkte
    Console.WriteLine();

    if (points < 3)
    {
        Console.WriteLine("Kopf hoch, das nächste Mal klappt das schon.");
    }
    else if (points == 3)
    {
        Console.WriteLine("Nicht schlecht!");
    }
    else if (points > 3)
    {
        Console.WriteLine("Gut gemacht!");
    }