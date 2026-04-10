namespace MyNovelProject
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
            while (LoginStatus.xClick == false)
            {
                switch (LoginStatus.currentScreen)
                {
                    case "default":
                        Application.Run(new Form1());
                        break;
                    case "LoginRequire":
                        Application.Run(new LoginRequire());
                        break;
                    case "LoginForm":
                        Application.Run(new LoginForm());
                        break;
                    case "RegisterForm":
                        Application.Run(new RegisterForm());
                        break;
                    case "UserForm":
                        Application.Run(new btnTrans(LoginForm.id));
                        break;
                    case "NovelDetail":
                        Application.Run(new NovelDetail(btnTrans.idNovel));
                        break;
                    case "ReadForm":
                        Application.Run(new ReadForm(NovelDetail.novelID));
                        break;
                    case "MyNovelStudio":
                        Application.Run(new MyNovelStudio(btnTrans.compareID));
                        break;
                }
            }
        }
    }
}