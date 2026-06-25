using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace SmartBuildHub1.Controllers
{
    public class HomeController : Controller
    {
        // GET: Home
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult Contact()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Contact(string name, string contact, string email, string subject, string message)
        {
            try
            {
                TempData["SuccessMessage"] = "Thank you! Your message has been sent successfully.";

                return RedirectToAction("Contact");
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Something went wrong. Please try again.";
                return View();
            }
        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Register(string fullName, string contactNo, string email, string password, string userType)
        {
            string connString = "Data Source=.;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    
                    using (SqlCommand cmd = new SqlCommand("sp_RegisterUser", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@FullName", fullName);
                        cmd.Parameters.AddWithValue("@ContactNo", contactNo);
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);
                        cmd.Parameters.AddWithValue("@UserType", userType); 

                        conn.Open();
                        cmd.ExecuteNonQuery(); // Run the SP
                    }
                }

                ViewBag.Message = "Registration Successful as " + userType + "!";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Error: " + ex.Message;
                return View();
            }
        }
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(string email, string password)
        {
            string connString = "Data Source=.;Initial Catalog=SmartBuildHub;Integrated Security=True;";

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_LoginUser", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@Email", email);
                        cmd.Parameters.AddWithValue("@Password", password);

                        conn.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Safe check: pehle check karein column null toh nahi
                                string id = reader["Id"] != DBNull.Value ? reader["Id"].ToString() : "";
                                string fullName = reader["FullName"] != DBNull.Value ? reader["FullName"].ToString() : "";
                                string userEmail = reader["Email"] != DBNull.Value ? reader["Email"].ToString() : "";
                                string userType = reader["UserType"] != DBNull.Value ? reader["UserType"].ToString().Trim() : "";

                                // Session setup
                                Session["UserId"] = id;
                                Session["UserName"] = fullName;
                                Session["UserEmail"] = userEmail;
                                Session["UserType"] = userType;

                                // Ab 'else if' ka sahi use:
                                if (userType.Equals("Home Owner", StringComparison.OrdinalIgnoreCase) ||
                                    userType.Equals("HomeWoner", StringComparison.OrdinalIgnoreCase))
                                {
                                    Session["HomeOwnerId"] = id;
                                    return RedirectToAction("HomeWonerDashboard", "HomeWoner");
                                }
                                else if (userType.Equals("Contractor", StringComparison.OrdinalIgnoreCase))
                                {
                                    Session["ContractorId"] = id;
                                    return RedirectToAction("ContractorDashboard", "Contractor");
                                }
                                else
                                {
                                    return RedirectToAction("Index", "Home");
                                }
                            }
                            else
                            {
                                ViewBag.Error = "Invalid Email Address or Password.";
                                return View();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ViewBag.Error = "Something went wrong: " + ex.Message;
                return View();
            }
        }
    }
}