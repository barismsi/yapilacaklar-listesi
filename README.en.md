<img src="docs/tasks.svg" width="100%" alt="Task List · C# and .NET 10" />

[ Türkçe ](README.md) · **English** &nbsp; / &nbsp; [Source](Program.cs)

My first C# project is a console task list with a Turkish interface. Add a task, list the current entries and mark one complete by number. The list lives in memory for one session.

## Run locally

Install the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), then run the following commands.

```sh
git clone https://github.com/barismsi/yapilacaklar-listesi.git
cd yapilacaklar-listesi
dotnet run
```

## Try it

| Key | Menu label | Action |
| --- | --- | --- |
| `1` | Görev ekle | Add a task. Try this twice. |
| `2` | Görevleri listele | Print the numbered list. |
| `3` | Görevi tamamla | Enter a task number to mark it complete. |
| `0` | Çıkış | Exit and clear the session. |

Mark task `1` complete and choose `2` again. The first line now ends in `(tamamlandı)`.

```text
1. İlk sahneyi hazırla (tamamlandı)
2. Işıkları ayarla
```

## Inside the loop

The constructor gives each `Gorev` a name and an initial state of `false`. A `while` loop keeps the menu open. A `for` loop calls `Yazdir` for each object. The user counts from one, so `gorevler[no - 1]` selects the right entry in the zero-based list.

If a task number is invalid, the `catch` block prints `Geçersiz numara!` and returns to the menu.

[Program.cs](Program.cs) &nbsp; · &nbsp; [Project settings](YapilacaklarListesi.csproj) &nbsp; · &nbsp; [Profile](https://github.com/barismsi)
