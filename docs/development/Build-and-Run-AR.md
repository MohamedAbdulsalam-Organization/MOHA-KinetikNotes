# بناء MOHA-KinetikNotes والتحقق منه

## الأدوات والبناء

- استخدم Windows x64 سحابيًا و‎.NET 10 SDK. بناء WPF العابر على Linux متى توفر ‎.NET باستخدام `-p:EnableWindowsTargeting=true` لا يتحقق من تشغيل التطبيق.
- الواجب فصل ثلاثة أدلة: اختبارات Core، بناء Windows وناتج التعبئة، وسلوك النوافذ على Windows. لا تعوّض صور الواجهة عن اختبار المؤشر والنسخ والتوافق.

```powershell
dotnet --info
dotnet run --project tests/Core.Tests/Core.Tests.csproj -c Release
dotnet build KinetikNotes.csproj -c Release
dotnet publish KinetikNotes.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:DebugType=none -o "$env:TEMP\moha-self"
dotnet publish KinetikNotes.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=none -o "$env:TEMP\moha-framework"
```

مسار الحزمة في GitHub Actions يضع اسم نوعها ونسختها وSHA مختصرًا داخل اسم ZIP. فك ضغط الملف في مجلد مؤقت مستقل لكل نوع، طابق `release-manifest.json` وملف `.sha256` الخارجي، ثم اختبر التشغيل من النسخة المفكوكة لا من مجلد البناء. لا تقل إن التشغيل دون Runtime ثبت إلا بإثبات ذلك على Windows نظيف. نوع framework-dependent يحتاج ‎.NET 10 Desktop Runtime x64.

## تحقق وظيفي وبصري

في جلسة Windows تفاعلية، شغّل هذا الأمر من الملف المفكوك، مع مجلد خالٍ مستقل لكل تجربة:

```powershell
Start-Process .\MOHA-KinetikNotes.exe -ArgumentList '--self-test "C:\Temp\moha-smoke-ar"' -Wait -PassThru
```

المخرج المتوقع من الفحص الأساسي: رمز خروج 0، `selftest.log` وصور WPF في `shots`. لا تستبدل نتائج هذه الآلية بتخيلات أو صور مصممة؛ لا تستدل منها على كل اختبارات الإدخال وObsidian. عند غياب جلسة Windows تفاعلية: **Blocked**، لا Passed. يتوقع أن يسجل تشغيل Actions تاريخ النتيجة والالتزام والبيئة. لا تنشر الإصدار تلقائيًا.

## قائمة التحقق اليدوي على ملفات اصطناعية

1. واجهة عربية وملاحظة إنجليزية (LTR)، واجهة إنجليزية وملاحظة عربية (RTL)، والنص المختلط في اللغتين على Auto. راقب ظهور RTL مع الأرقام والأقواس قبل وبعد إعادة الفتح.
2. قص/لصق، تحرك بين الحروف والكلمات وHome/End، تحديد واستبدال ثم تراجع، تشكيل وحروف متصلة، التفاف وتحرير كتلة Markdown.
3. اختبر من المكتبة والالتقاط السريع وملاحظة سطح المكتب. جرّب التذكير والاختصار العام والتثبيت على الحافتين، والسحب إلى اليمين واليسار.
4. اختبر سمات Signal وRunner والقياس 100% و125% و150% و200%. حدّد أي سطر يتم اقتصاصه.
5. افتح Markdown في محرر خارجي وObsidian إن توفر. نفّذ تعارض تحرير من نسختين مؤقتتين؛ تحقق أن كلا التغييرين محفوظ وأن المعاينة عادت دون اضطراب.
