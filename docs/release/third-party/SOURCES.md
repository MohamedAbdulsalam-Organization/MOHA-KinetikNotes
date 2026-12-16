# إشعارات المكونات

ترخيص التطبيق الأصلي في ملف LICENSE في جذر الحزمة. الإشعارات المرفقة:
- AvalonEdit: https://github.com/icsharpcode/AvalonEdit/blob/v6.3.0/LICENSE
- Microsoft .NET Runtime: https://github.com/dotnet/runtime/tree/v10.0.0
- Microsoft WPF: https://github.com/dotnet/wpf/tree/v10.0.0

الإشعارات الأساسية لإصدار .NET 10 أعلاه لا تغني عن الإشعارات الرسمية لنسخة خدمة Microsoft التي اختارها `dotnet publish`، إن اختلفت. عند التوزيع النهائي راجع الحزم التي يشير إليها project.assets.json وتحقق من إرفاق إشعاراتها المطابقة. حزمة framework-dependent لا تتضمن .NET Desktop Runtime.
