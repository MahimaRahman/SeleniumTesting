using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

class Program
{

    static void homePage(IWebDriver driver)
    {
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app");


    }

    static void login(IWebDriver driver)
    {
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        //if (driver.PageSource.Contains("jcri"))
        //{
        //    Console.WriteLine("found");
        //}

        //IWebElement bellButton = driver.FindElement(
        //    By.XPath("//button[text()='🔔']")
        //);
        //        bellButton.Click();


        // Print URL
        //Console.WriteLine("Current URL after login: " + driver.Url);

        //// Take screenshot
        //Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
        //screenshot.SaveAsFile("login_result.png");


    }

    static void EmptyPassword(IWebDriver driver)
    {

        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='email']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.Clear();

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));
        Console.ReadLine();
        driver.Quit();
    }

    static void SearchFeature(IWebDriver driver)
    {

        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        IWebElement searchInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='Search Employee by Id']")));
        searchInput.SendKeys("4878488");
    }





    static void AddEmptyEmployee(IWebDriver driver)
    {

        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        IWebElement addEmployeeButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//a[@href='/addemployee']"))
            );
        addEmployeeButton.Click();

        wait.Until(d => d.Url.Contains("/addemployee"));

        IWebElement addButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Submit Employee Data']"))
            );
        addButton.Click();
        Console.ReadLine();
        driver.Quit();

    }


    //add employee for sir

    static void AddEmployee(IWebDriver driver)
    {

        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        IWebElement addEmployeeButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//a[@href='/addemployee']"))
            );
        addEmployeeButton.Click();

        wait.Until(d => d.Url.Contains("/addemployee"));


        IWebElement fileInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='file']"))
        );
        fileInput.SendKeys(@"E:\backgroundImage\siamak-qcHGaom4zhQ-unsplash.jpg");

        IWebElement name = driver.FindElement(By.CssSelector("input[placeholder='Full Name']"));
        name.SendKeys("John Doe");

        IWebElement email = driver.FindElement(By.CssSelector("input[placeholder='Email (@nexabyte.tech)']"));
        email.SendKeys("john@nexabyte.tech");

        IWebElement gender = driver.FindElement(By.XPath("(//select)[1]"));
        gender.SendKeys("Male");

        IWebElement status = driver.FindElement(By.XPath("(//select)[2]"));
        status.SendKeys("Active");

        IWebElement joinDate = driver.FindElement(By.CssSelector("input[type='date']"));
        joinDate.SendKeys("2024-01-01");

        IWebElement salary = driver.FindElement(By.CssSelector("input[placeholder='Salary']"));
        salary.SendKeys("50000");

        IWebElement age = driver.FindElement(By.CssSelector("input[placeholder='Age']"));
        age.SendKeys("25");

        IWebElement phone = driver.FindElement(By.CssSelector("input[placeholder='Phone (11 digits)']"));
        phone.SendKeys("01712345678");

        IWebElement submitButton = wait.Until(
            ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Submit Employee Data']"))
        );
        submitButton.Click();

    }

    static void updateEmployee(IWebDriver driver)
    {
        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        IWebElement profileButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//a[@href='/dashboard/58684']"))
            );
        profileButton.Click();



        IWebElement updateButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Update Information']"))
            );

        updateButton.Click();

        IWebElement saveUpdateButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Save Changes']"))
            );

        IWebElement updateName = driver.FindElement(By.XPath("//input[@placeholder='Full Name']"));
        updateName.SendKeys("updatedTest");


        saveUpdateButton.Click();

        Console.ReadLine();
        driver.Quit();

    }


    //// 🔹 Step 5: Upload Image
    //IWebElement fileInput = wait.Until(
    //    ExpectedConditions.ElementIsVisible(By.XPath("//input[@type='file']"))
    //);
    //fileInput.SendKeys(@"E:\backgroundImage\siamak-qcHGaom4zhQ-unsplash.jpg");

    //    // 🔹 Step 6: Fill form

    //    // Full Name
    //    IWebElement name = driver.FindElement(By.CssSelector("input[placeholder='Full Name']"));
    //name.SendKeys("John Doe");

    //    // Email
    //    IWebElement email = driver.FindElement(By.CssSelector("input[placeholder='Email (@nexabyte.tech)']"));
    //email.SendKeys("john@nexabyte.tech");

    //    // Gender
    //    IWebElement gender = driver.FindElement(By.XPath("(//select)[1]"));
    //gender.SendKeys("Male");

    //    // Status
    //    IWebElement status = driver.FindElement(By.XPath("(//select)[2]"));
    //status.SendKeys("Active");

    //    // Join Date
    //    IWebElement joinDate = driver.FindElement(By.CssSelector("input[type='date']"));
    //joinDate.SendKeys("2024-01-01");

    //    // Salary
    //    IWebElement salary = driver.FindElement(By.CssSelector("input[placeholder='Salary']"));
    //salary.SendKeys("50000");

    //    // Age
    //    IWebElement age = driver.FindElement(By.CssSelector("input[placeholder='Age']"));
    //age.SendKeys("25");

    //    // Phone
    //    IWebElement phone = driver.FindElement(By.CssSelector("input[placeholder='Phone (11 digits)']"));
    //phone.SendKeys("01712345678");

    //    // 🔹 Step 7: Submit
    //    IWebElement submitButton = wait.Until(
    //        ExpectedConditions.ElementToBeClickable(By.XPath("//button[text()='Submit Employee Data']"))
    //    );
    //submitButton.Click();

    static void PostAnnouncement(IWebDriver driver)
    {

        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        IWebElement announcementButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//a[@href='/announcement']"))
            );
        announcementButton.Click();

        wait.Until(d => d.Url.Contains("/announcement"));

        IWebElement subjectInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='Subject']"))
        );
        subjectInput.SendKeys("University Closed");

        IWebElement messageInput = driver.FindElement(By.XPath("//textarea[@placeholder='Write announcement details']"));
        messageInput.SendKeys("University Will be Closed Due to Holiday");

        IWebElement addMessageButton = driver.FindElement(By.XPath("//button[text()='Post Announcement']"));
        addMessageButton.Click();



    }


    static void sendEmail(IWebDriver driver)
    {

        // Open login page
        driver.Navigate().GoToUrl("https://software-company-erp-system-fronten.vercel.app/login");

        // Explicit wait
        WebDriverWait wait = new WebDriverWait(driver, TimeSpan.FromSeconds(50));

        // Fill email
        IWebElement emailInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='exmp@nexabyte.tech.com']"))
        );
        emailInput.SendKeys("test@nexabyte.tech.com");

        // Fill password
        IWebElement passwordInput = driver.FindElement(By.XPath("//input[@type='password']"));
        passwordInput.SendKeys("aswwAgdygwd12");

        // Click login button
        IWebElement loginButton = driver.FindElement(By.XPath("//button[text()='Sign In']"));
        loginButton.Click();

        // Wait for dashboard redirect
        wait.Until(d => d.Url.Contains("/dashboard"));

        IWebElement announcementButton = wait.Until(
                ExpectedConditions.ElementToBeClickable(By.XPath("//a[@href='/email']"))
            );
        announcementButton.Click();

        wait.Until(d => d.Url.Contains("/email"));

        IWebElement userInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='email@example.com']"))
        );
        userInput.SendKeys("mohammadanas241@gmail.com");

        IWebElement subjectInput = wait.Until(
            ExpectedConditions.ElementIsVisible(By.XPath("//input[@placeholder='Enter subject']"))
        );
        subjectInput.SendKeys("Your Login Credentials");

        IWebElement messageInput = driver.FindElement(By.XPath("//textarea[@placeholder='Type your message']"));
        messageInput.SendKeys("These messages are for your login credentials");

        IWebElement addMessageButton = driver.FindElement(By.XPath("//button[text()='Send Email']"));
        addMessageButton.Click();


    }


    static void Main(string[] args)
    {
        IWebDriver driver = new ChromeDriver();
        driver.Manage().Window.Maximize();



        //homePage(driver);
        login(driver);
        //SearchFeature(driver);
        //AddEmployee(driver);
        //PostAnnouncement(driver);
        //sendEmail(driver);

    }
}