# Лабораторна робота №4 — варіант №15
**Тема:** Тестування продуктивності з використанням JMeter  
**Об'єкт:** https://www.amazon.com/

## Відкрити в JMeter (Windows)
1. Встановити Java 17+ (рекомендовано), наприклад Microsoft Build of OpenJDK:
   https://learn.microsoft.com/java/openjdk/download
2. Завантажити офіційний Apache JMeter 5.6.3 (Binaries ZIP) і розпакувати:
   https://jmeter.apache.org/download_jmeter.cgi
3. У папці apache-jmeter-5.6.3/bin двічі клацнути jmeter.bat.
4. У програмі: File → Open → Lab4_Amazon.jmx.
5. У лівому дереві розгорнути Thread Group. Один раз натиснути зелений Start.
6. Після завершення вибрати Summary Report, Aggregate Report та View Results Tree.
   Зафіксувати фактичні результати й зробити скриншот.

**Важливо:** план обмежений одним потоком і не більше ніж трьома
послідовними GET-запитами з паузою 5 с. У разі помилки (перенаправлення,
HTTP 403/429/503, CAPTCHA, тайм-аут тощо) потік припиниться. Не збільшувати
кількість потоків/циклів і не обходити захист сайту. Вимірюється HTTP-відповідь
головної сторінки, а не повний час рендерингу браузером.

## Консольний запуск і HTML-звіт
Замість запуску в GUI (не одночасно) відкрити PowerShell у папці з файлом
Lab4_Amazon.jmx і виконати, замінивши шлях до JMeter на свій:

```powershell
$jm = "C:\apache-jmeter-5.6.3\bin\jmeter.bat"
$stamp = Get-Date -Format "yyyyMMdd-HHmmss"
& $jm -n -t ".\Lab4_Amazon.jmx" -l ".\amazon-$stamp.jtl" -e -o ".\dashboard-$stamp"
```

У створеній папці dashboard-* відкрити index.html. Файл JTL містить фактичні
часи та статуси запитів. Якщо виникає блокування, не повторювати тести.

## Що демонструвати викладачу
- Thread Group: 1 thread, ramp-up 1 s, Loop Count 3.
- HTTP Request: HTTPS, www.amazon.com, GET /, тайм-аути, без перенаправлень.
- Constant Timer: 5000 ms.
- Response Assertion: HTTP 200 без сторінки перевірки роботів.
- View Results Tree: фактичний статус і час кожного запиту.
- Summary Report: # Samples, Average, Min, Max, Error %, Throughput.
- Aggregate Report: медіана та процентилі, лише описові для такої малої вибірки.

Робота є обмеженим базовим вимірюванням, а не стрес-тестом чи доказом
пропускної здатності Amazon.

## Результати за 7 грудня 2026 року

За два запуски JMeter виконав 6 запитів. Усі відповіді пройшли перевірки. Середній час відповіді становив 866 мс, медіана — 936 мс, мінімум — 670 мс, максимум — 999 мс.

Папка [evidence](evidence/) містить скриншоти та дві таблиці CSV з перенесеними зі скриншотів показниками. Значення часу для кожного запиту окремо не збереглися.
