using GPMVVM.Helpers;
using GPMVVM.Models;

namespace GRC7S;

public static class Extension
{
    public static bool IsReaderInput;
    public static bool IsGodMode;

    public static void UsersToCSVFILE(this IEnumerable<User> users, string path) => FastCSV.WriteFile(path,
                                                                                                      [
                                                                                                          "名稱",
                                                                                                          "密碼",
                                                                                                          "層級"
                                                                                                      ],
                                                                                                      ',',
                                                                                                      users,
                                                                                                      o =>
                                                                                                      [
                                                                                                          o.Name,
                                                                                                          o.Password,
                                                                                                          o.Level.ToString()
                                                                                                      ]);

    public static List<User> UsersFromCSVFILE(string path) => FastCSV.ReadFile<User>(path,
                                                                                     ',',
                                                                                     (o, c) =>
                                                                                     {
                                                                                         o.Name     = c[0];
                                                                                         o.Password = c[1];
                                                                                         if (Enum.TryParse<UserLevel>(c[2], out var lv))
                                                                                         {
                                                                                             o.Level = lv;
                                                                                         }

                                                                                         return true;
                                                                                     });
}