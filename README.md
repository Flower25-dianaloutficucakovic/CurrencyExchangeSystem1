NAME: DIANA 

SURNAME: LOUTFI CUCAKOVIC 

COURSE: NETWORK APPLICATION DEVELOPMENT 

SUPERVISOR: MARCIN KACPROWICZ UV 

DATE PROJECT: 18th of June 

STUDENT ID: 45559 

STEPS ON HOW DO IT THE EXCHANGE CURRENCY PROJECT: 

Step 1: Create the Main Solution
Open Microsoft Visual Studio.

On the startup window, click Create a new project on the right side.

In the search box at the top, type Blank Solution.

Select Blank Solution from the list and click Next.

Configure your new project screen:

Project name: Type exactly CurrencyExchangeSystem1 (as you requested).

Location: Leave it as default or choose a folder you remember.

This project establishes the foundational architecture for a multi-layered, enterprise-grade Currency Exchange System using a decoupled, service-oriented design pattern. The solution is structured into three distinct layers: a Data Layer (CurrencyExchange.Data) built as a C# Class Library to manage database interactions; a Service/Logic Layer (CurrencyExchange.Service) utilizing Windows Communication Foundation (WCF) to securely handle backend business operations; and a Client Layer (CurrencyExchange.Client) designed as an ASP.NET Core MVC web application to deliver a dynamic user dashboard and analytical charts. By configuring a multiple-startup environment, the client interface and the backend service launch simultaneously to simulate real-time data communication. Ultimately, this system will process live financial metrics, dynamically calculating real-time transactional spreads—such as buying and selling rates with integrated margin percentages—for major global currencies like USD and GBP.

To run this project completely from scratch now that your code files are ready, follow these exact step-by-step actions inside Microsoft Visual Studio.

---

## The Official "How to Run" Execution Manual

### Step 1: Add the WCF Service Connection to Your Client App

Before hitting start, the Web Dashboard (`CurrencyExchange.Client`) needs to know the exact communication address of the WCF Service (`CurrencyExchange.Service`).

1. Look at your **Solution Explorer** window on the right side of Visual Studio.
2. Expand the `CurrencyExchange.Client` project folder by clicking the small arrow next to it.
3. Right-click on the word **Dependencies** (or **References** in older versions) directly under the client project name.
4. Click on **Add Service Reference** from the context menu.
5. In the pop-up panel, choose **WCF Web Service** and click **Next**.
6. Click the **Discover** button on the right side. Visual Studio will search your workspace automatically and find your `CurrencyExchange.Service`.
7. Click **Finish**. Visual Studio will write the hidden code network required to link the projects.

---

### Step 2: Set the Launch Profile Properties

You must tell Visual Studio to wake up both your logic system and your web screen at the exact same moment.

1. Right-click the absolute highest line in your Solution Explorer: **`Solution 'CurrencyExchangeSystem1'`**.
2. Click **Properties** at the very bottom of that menu.
3. In the left column of the settings popup, click on **Startup Project**.
4. Click the empty circular choice bubble for **Multiple startup projects**.
5. Look at the action list grid and make these selections from the drop-downs:
* Change **`CurrencyExchange.Client`** from *None* to **Start**.
* Change **`CurrencyExchange.Service`** from *None* to **Start**.
* Leave *`CurrencyExchange.Data`* set to **None**.


6. Click the **Apply** button, then click the **OK** button. Your window will close and save.

---

### Step 3: Compile and Execute (Pressing Play)

1. Look at the top center of your Visual Studio window for the bright green solid play triangle button labeled **Start** (or **IIS Express** / **Multiple Projects**).
2. Click that **Green Play Button** (or simply tap the **F5** key on your physical keyboard).
3. A command window will quickly open in the background to host your WCF Service logic.
4. A second later, your default internet browser window (Chrome, Edge, or Firefox) will pop open automatically to your new interface!

---

### Step 4: Testing Your New System On-Screen

Once the dashboard renders in your browser window, verify everything works using these sample variables for your upcoming teacher evaluation:

1. Locate the **New Exchange Transaction** input card on the left side of your screen.
2. Switch the **Operation Type** dropdown to: `We SELL To Customer (2% Margin Added)`.
3. Select the **Target Currency**: `USD - US Dollar`.
4. Type `500` into the box for **Amount to Exchange**.
5. Click the large blue button: **Run Transaction Math**.
6. The green box will instantly update to display a total calculated cost of **`550.80`** Local Currency units, proving that your system architecture is fully operational!

