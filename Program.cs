using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GroundSatellite
{
	class Program
	{
		SqlConnection cn = new SqlConnection("data source=JANSI\\MSSQLSERVER01;initial catalog=GroundSatellite;integrated security=sspi");
		static string GetSatelliteCode()
		{
			while (true)
			{
				Console.Write("SatelliteCode [JIO-LEO-0001]: ");
				string s = Console.ReadLine().Trim().ToUpper();
				if (Regex.IsMatch(s, @"^JIO-LEO-\d{4}$"))
					return s;
				Console.WriteLine("ERROR: INVALID FORMAT! Correct format is JIO-LEO-0001");
			}
		}
		static int GetOrbitHeight()
		{
			while (true)
			{
				Console.Write("OrbitHeight [400-900]: ");
				if (int.TryParse(Console.ReadLine(), out int h) && h >= 400 && h <= 900)
					return h;
				Console.WriteLine("ERROR: INVALID FORMAT! Enter 400 to 900 only (as per your data 450-800)");
			}
		}
		static string GetLaunchStatus()
		{
			while (true)
			{
				Console.Write("LaunchStatus [Operational/Deployed/Proposed/Archived]: ");
				string s = Console.ReadLine().Trim();
				string up = s.ToUpper();
				if (up == "OPERATIONAL" || up == "DEPLOYED" || up == "PROPOSED" || up == "ARCHIVED" || up == "ARCVIVED")
					return s;
				Console.WriteLine("ERROR: INVALID FORMAT! Only Operational, Deployed, Proposed, Archived allowed!");
			}
		}
		static string GetCoverageZone()
		{
			while (true)
			{
				Console.Write("CoverageZone [Pan-India/Rural/Maritime]: ");
				string s = Console.ReadLine().Trim().ToUpper();
				if (s == "PAN-INDIA" || s == "RURAL" || s == "MARITIME")
					return s;
				Console.WriteLine("ERROR: INVALID FORMAT! Only Pan-India, Rural, Maritime! You wrote: " + s);
			}
		}
		static string GetGroundStation()
		{
			while (true)
			{
				Console.Write("GroundStation [Bangalore/Mumbai/Delhi]: ");
				string s = Console.ReadLine().Trim().ToUpper();
				if (s == "BANGALORE" || s == "MUMBAI" || s == "DELHI")
					return s;
				Console.WriteLine("ERROR: INVALID FORMAT! Only Bangalore, Mumbai, Delhi allowed!");
			}
		}
		static int GetSignalStrength()
		{
			while (true)
			{
				Console.Write("SignalStrength [0-100]: ");
				if (int.TryParse(Console.ReadLine(), out int ss) && ss >= 0 && ss <= 100)
					return ss;
				Console.WriteLine("ERROR: INVALID FORMAT! Enter 0 to 100 only!");
			}
		}
		static DateTime? GetLastContact()
		{
			while (true)
			{
				Console.Write("LastContact [yyyy-mm-dd or press ENTER for NULL]: ");
				string s = Console.ReadLine().Trim();
				if (string.IsNullOrEmpty(s))
					return null; 
				if (DateTime.TryParse(s, out DateTime dt))
					return dt;

				Console.WriteLine("ERROR: INVALID FORMAT! Enter date like 2026-10-15 or leave empty for NULL");
			}
		}	
		 static void Main(string[] args)
		 {
			string choice;
            while(true)
			{
				Console.WriteLine("\n=======Ground Station=======");
				Console.WriteLine("1.Add Details");
				Console.WriteLine("2.Modify");
				Console.WriteLine("3.Deletion");
				Console.WriteLine("4.Display");
				Console.WriteLine("5.Exit");
				Console.WriteLine("Enter your choice(1-5):");
				choice = Console.ReadLine();
				try
				{
					switch (choice)
					{
						case "1":
							AddSatellite();
							break;
						case "2":
							ModifySatellite();
							break;
						case "3":
							DeletionSatellite();
							break;
						case "4":
							DisplaySatellite();
							break;
						case "5":
							Console.WriteLine("Exiting Application closed...Thank you!");
							return;
						default:
							Console.WriteLine("invalid choice! Enter 1 to 5.");
							break;
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine("Error:" + ex.Message);
				}
				Console.WriteLine("\n press enter to continue main menu");
				Console.ReadLine();
			} 								    
		 } 			      		
		 static void AddSatellite( )
	     {
			try
			{
				string SC = GetSatelliteCode();
				int OH = GetOrbitHeight();
				string LS = GetLaunchStatus();
				string CZ = GetCoverageZone();
				string GS = GetGroundStation();
				int SS = GetSignalStrength();
				DateTime? date = GetLastContact();
				SqlConnection cn = new SqlConnection("data source=JANSI\\MSSQLSERVER01;initial catalog=GroundSatellite;integrated security=sspi");
				cn.Open();
				SqlCommand cmd = new SqlCommand("sp_LeoSatellites", cn);
				cmd.CommandType = System.Data.CommandType.StoredProcedure;
				SqlParameter p1 = new SqlParameter("@Action", System.Data.SqlDbType.VarChar, 20);
				p1.Value = "Add";
				SqlParameter p2 = new SqlParameter("@SatelliteCode", System.Data.SqlDbType.VarChar, 50);
				p2.Value = SC;
				SqlParameter p3 = new SqlParameter("@OrbitHeight", System.Data.SqlDbType.Int);
				p3.Value = OH;
				SqlParameter p4 = new SqlParameter("@LaunchStatus", System.Data.SqlDbType.VarChar, 50);
				p4.Value = LS;
				SqlParameter p5 = new SqlParameter("@CoverageZone", System.Data.SqlDbType.VarChar, 50);
				p5.Value = CZ;
				SqlParameter p6 = new SqlParameter("@GroundStation", System.Data.SqlDbType.VarChar, 100);
				p6.Value = GS;
				SqlParameter p7 = new SqlParameter("@SignalStrength", System.Data.SqlDbType.Int);
				p7.Value = SS;
				SqlParameter p8 = new SqlParameter("@LastContact", System.Data.SqlDbType.Date);
				if (date == null)
					p8.Value = DBNull.Value;
				else
					p8.Value = date;
				cmd.Parameters.Add(p1);
				cmd.Parameters.Add(p2);
				cmd.Parameters.Add(p3);
				cmd.Parameters.Add(p4);
				cmd.Parameters.Add(p5);
				cmd.Parameters.Add(p6);
				cmd.Parameters.Add(p7);
				cmd.Parameters.Add(p8);
				cmd.ExecuteNonQuery();
				Console.WriteLine("*** AddDetails Success***");
				cn.Close();
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error:" + ex.Message);
			}
			
         }
		static void ModifySatellite()
		{
			try
			{
				Console.WriteLine("Enter SatelliteId to Modify:");
				int SId = int.Parse(Console.ReadLine());
				string SC = GetSatelliteCode();
				int OH = GetOrbitHeight();
				string LS = GetLaunchStatus();
				string CZ = GetCoverageZone();
				string GS = GetGroundStation();
				int SS = GetSignalStrength();
				DateTime? date = GetLastContact();
				SqlConnection cn = new SqlConnection("data source=JANSI\\MSSQLSERVER01;initial catalog=GroundSatellite;integrated security=sspi");
				cn.Open();
				SqlCommand cmd = new SqlCommand("sp_LeoSatellites", cn);
				cmd.CommandType = System.Data.CommandType.StoredProcedure;
				SqlParameter p1 = new SqlParameter("@Action", System.Data.SqlDbType.VarChar, 20);
				p1.Value = "Modify";
				SqlParameter p2 = new SqlParameter("@SatelliteId", System.Data.SqlDbType.VarChar, 50);
				p2.Value = SId;
				SqlParameter p3 = new SqlParameter("@SatelliteCode", System.Data.SqlDbType.VarChar, 50);
				p3.Value = SC;
				SqlParameter p4 = new SqlParameter("@OrbitHeight", System.Data.SqlDbType.Int);
				p4.Value = OH;
				SqlParameter p5 = new SqlParameter("@LaunchStatus", System.Data.SqlDbType.VarChar, 50);
				p5.Value = LS;
				SqlParameter p6 = new SqlParameter("@CoverageZone", System.Data.SqlDbType.VarChar, 50);
				p6.Value = CZ;
				SqlParameter p7 = new SqlParameter("@GroundStation", System.Data.SqlDbType.VarChar, 100);
				p7.Value = GS;
				SqlParameter p8 = new SqlParameter("@SignalStrength", System.Data.SqlDbType.Int);
				p8.Value = SS;
				SqlParameter p9 = new SqlParameter("@LastContact", System.Data.SqlDbType.Date);
				p9.Value = date;
				cmd.Parameters.Add(p1);
				cmd.Parameters.Add(p2);
				cmd.Parameters.Add(p3);
				cmd.Parameters.Add(p4);
				cmd.Parameters.Add(p5);
				cmd.Parameters.Add(p6);
				cmd.Parameters.Add(p7);
				cmd.Parameters.Add(p8);
				cmd.ExecuteNonQuery();
				Console.WriteLine("*** ModifyDetails Success***");
				cn.Close();
			}
			catch (Exception ex)
			{
				Console.WriteLine("Modify Failed: " + ex.Message);

			}			
		}
		static void DeletionSatellite()
		{
			try
			{
				Console.WriteLine("Enter SatelliteId to delete:");
				int SId = int.Parse(Console.ReadLine());
				SqlConnection cn = new SqlConnection("data source=JANSI\\MSSQLSERVER01;initial catalog=GroundSatellite;integrated security=sspi");
				cn.Open();
				SqlCommand cmd = new SqlCommand("sp_LeoSatellites", cn);
				cmd.CommandType = System.Data.CommandType.StoredProcedure;
				SqlParameter p1 = new SqlParameter("@Action", System.Data.SqlDbType.VarChar, 20);
				p1.Value = "Deletion";
				SqlParameter p2 = new SqlParameter("@SatelliteId", System.Data.SqlDbType.Int);
				p2.Value = SId;
				cmd.Parameters.Add(p1);
				cmd.Parameters.Add(p2);
				int rows = cmd.ExecuteNonQuery();
				if (rows > 0)
					Console.WriteLine("*** ID " + SId + " deleted succesfully***");
				else
					Console.WriteLine("SatelliteId not found");
				cn.Close();
			}
			catch(Exception ex)
			{
				Console.WriteLine("Delete Failed:" + ex.Message);
			}			
		}
		static void DisplaySatellite()
		{
			SqlConnection cn = new SqlConnection("data source=JANSI\\MSSQLSERVER01;initial catalog=GroundSatellite;integrated security=sspi");
			cn.Open();
			SqlCommand cmd = new SqlCommand("sp_LeoSatellites", cn);
			cmd.CommandType = System.Data.CommandType.StoredProcedure;
			SqlParameter p1 = new SqlParameter("@Action", System.Data.SqlDbType.VarChar, 20);
			p1.Value = "Display";
			cmd.Parameters.Add(p1);
			 SqlDataReader dr = cmd.ExecuteReader();
			{
				Console.WriteLine(
				"{0,-5} {1,-18} {2,-13} {3,-16} {4,-15} {5,-18} {6,-15} {7,-12}",
				"ID", "SatelliteCode", "OrbitHeight", "LaunchStatus",
				"CoverageZone", "GroundStation", "SignalStrength", "LastContact");
				Console.WriteLine(new string('-', 120));

				if (!dr.HasRows)
				{
					Console.WriteLine("No records found.");
				}

				while (dr.Read())
				{
					Console.WriteLine(
				 "{0,-5} {1,-18} {2,-13} {3,-16} {4,-15} {5,-18} {6,-15} {7,-12}",
					dr["SatelliteId"],
				 dr["SatelliteCode"],
				 dr["OrbitHeight"],
				  dr["LaunchStatus"],
				  dr["CoverageZone"],
				  dr["GroundStation"],
				  dr["SignalStrength"],
							dr["LastContact"] == DBNull.Value
			       ? "NULL"
		             : Convert.ToDateTime(dr["LastContact"]).ToString("yyyy-MM-dd")

				  );
				}
				Console.WriteLine(new string('-', 120));
				dr.Close();
				cn.Close();

			}
		}		
		static void Exit()
		{
			Console.WriteLine("Thank you!");
			Console.WriteLine("******Application closed.******");
			Environment.Exit(0);
		}
	}
	public class GroundStation
	{
		public int SatelliteId ;
		public string SatelliteCode ; 
		public int OrbitHeight ;
		public string LaunchStatus ;
		public string CoverageZone ; 
		public string Station ; 
		public int SignalStrength ; 
	}	
}

