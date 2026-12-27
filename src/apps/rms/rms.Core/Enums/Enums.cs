using System;
using System.Collections.Generic;

namespace RMS.Enums
{
    public class PROJECT_BILLING_TYPE
    {
        public static string FLAT_RATE = "flat_rate";
        public static string HOURLY_RATE = "hourly_rate";
    }

    public class PROJECT_TYPE
    {
        public static string DIFINITIVE_STUDY = "definitive_study";
        public static string PRE_INVESTMENT_STUDY = "pre_investment_study";
        public static string SUPERVISION = "supervision";
        public static string MANAGEMENT = "management";
        public static string CONCEPTUAL_STUDY = "conceptual_study";
        public static string SERVICE_LEVEL = "service_level";
        public static string TECH_REPORT = "technical_report";
        public static string INVENTORY_WORK = "inventory_work";
    }

     public class PROJECT_DIVISION
    {
        public static string ROAD = "road";
        public static string BUILDING = "building";
        public static string MANAGEMENT = "management";
        public static string IRRIGATION = "irrigation";
    }

    public class PROJECT_RESOURCE_TYPE
    {
        public static string SERVICE = "service";
        public static string LABOR = "labor";
        public static string EQUIPMENT = "equipment";
        public static string MATARIAL = "materials";
        public static string MONEY = "money";
        public static string SPACE = "space";
        public static string TIME = "time";
    }

    public static class PROJECT_STATUS_TYPE
    {
        public const string INITIATON = "project_initiation";
        public const string QUOTE = "project_quote";
        public const string PLANNING = "project_planning";
        public const string EXECUTION = "project_execution";
        public const string MONITOR = "project_monitor";
        public const string CLOSURE = "project_closure";
    }

    public static class PROJECT_STATUS_TYPE_GROUP
    {
        public const string LEAD = "lead";
        public const string QUOTE = "quote";
        public const string PROJECT = "project";
    }
}