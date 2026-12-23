using CXCCore;
using CXCCore.Utility.CustomException;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CXC.Elevate.Utility
{
    public static class Elevate_Helper
    {
        private static readonly string MAPPING_ENTITY_GENDER = "GENDER";
        private static readonly string MAPPING_ENTITY_PATIENTRELATIONSHIP = "PATIENTRELATIONSHIP";
        private static readonly string MAPPING_ENTITY_CHANNEL = "CHANNEL";
        private static readonly string MAPPING_ENTITY_INOUTNETWORK = "INOUTNETWORK";
        private static readonly string MAPPING_ENTITY_STATE = "STATE";

        private static readonly IDictionary<String, String> genderCodes = new Dictionary<String, String>
        {
            {"M", "M" },
            {"F", "F" },
            {"O", "O" },
            { "", "O" },

            {"MALE", "M" },
            {"FEMALE", "F" },
            {"OTHER", "O" }

        };

        private static readonly IDictionary<String, String> relationshipCodes = new Dictionary<String, String>
        {
            { "00", "S" },
            { "0", "S" },

            { "OTHER", "O" },
            { "O", "O" },
            { "", "O" }
        };

        private static readonly IDictionary<String, String> channelCodes = new Dictionary<String, String>
        {
            { "H", "M" },
            { "P", "P" },
            { "D", "D" },
            { "V", "V" },
            
            { "MEDICAL", "M" },
            { "PHARMA", "P" },
            { "DENTAL", "D" },
            { "VISION", "V" },

            { "PRESCRIPTION", "P" },
            { "RX", "P" },

        };

        private static readonly IDictionary<String, String> inOutNetworkCodes = new Dictionary<String, String>
        {
            { "I-INNETWORK", "I" },
            { "O-OUTOFNETWORK", "O" },
            { "", "" }
        };
               
        private static readonly IDictionary<String, String> statesCodes = new Dictionary<String, String> {
                {"ALABAMA","AL"},
                {"ALASKA","AK"},
                {"ARIZONA","AZ"},
                {"ARKANSAS","AR"},
                {"CALIFORNIA","CA"},
                {"COLORADO","CO"},
                {"CONNECTICUT","CT"},
                {"DELAWARE","DE"},
                {"DISTRICTOFCOLUMBIA","DC"},
                {"FLORIDA","FL"},
                {"GEORGIA","GA"},
                {"HAWAII","HI"},
                {"IDAHO","ID"},
                {"ILLINOIS","IL"},
                {"INDIANA","IN"},
                {"IOWA","IA"},
                {"KANSAS","KS"},
                {"KENTUCKY","KY"},
                {"LOUISIANA","LA"},
                {"MAINE","ME"},
                {"MARYLAND","MD"},
                {"MASSACHUSETTS","MA"},
                {"MICHIGAN","MI"},
                {"MINNESOTA","MN"},
                {"MISSISSIPPI","MS"},
                {"MISSOURI","MO"},
                {"MONTANA","MT"},
                {"NEBRASKA","NE"},
                {"NEVADA","NV"},
                {"NEWHAMPSHIRE","NH"},
                {"NEWJERSEY","NJ"},
                {"NEWMEXICO","NM"},
                {"NEWYORK","NY"},
                {"NORTHCAROLINA","NC"},
                {"NORTHDAKOTA","ND"},
                {"OHIO","OH"},
                {"OKLAHOMA","OK"},
                {"OREGON","OR"},
                {"PENNSYLVANIA","PA"},
                {"RHODEISLAND","RI"},
                {"SOUTHCAROLINA","SC"},
                {"SOUTHDAKOTA","SD"},
                {"TENNESSEE","TN"},
                {"TEXAS","TX"},
                {"UTAH","UT"},
                {"VERMONT","VT"},
                {"VIRGINIA","VA"},
                {"WASHINGTON","WA"},
                {"WESTVIRGINIA","WV"},
                {"WISCONSIN","WI"},
                {"WYOMING","WY"},
                { "", "" }
           };




        public static string GetGenderMappedValue(string valueInCarrierFeed)
        {
            return GetMappedValue( MAPPING_ENTITY_GENDER, genderCodes, valueInCarrierFeed);
        }

        public static string GetStateMappedValue(string valueInCarrierFeed)
        {
            return GetMappedValue(MAPPING_ENTITY_STATE, statesCodes, valueInCarrierFeed);
        }

        public static string GetChannelMappedValue(string valueInCarrierFeed)
        {
            return GetMappedValue(MAPPING_ENTITY_CHANNEL, channelCodes, valueInCarrierFeed);
        }

        public static string GetRelationshipCodesMappedValue(string valueInCarrierFeed)
        {
            return GetMappedValue(MAPPING_ENTITY_PATIENTRELATIONSHIP, relationshipCodes, valueInCarrierFeed, true);
        }

        public static string GetInOutNetworkCodesMappedValue(string valueInCarrierFeed)
        {
            return GetMappedValue(MAPPING_ENTITY_INOUTNETWORK, inOutNetworkCodes, valueInCarrierFeed);
        }

        private static string GetMappedValue(string mappingEntity, IDictionary<String, String> mapping, string valueInCarrierFeed, bool resetInvalidValue = false)
        {
            //Note: This method assumes that all the keys in the mapping collection are upper case and without spaces
            //Note: This method assumes that all the mapped values in TPA Claims import specifications are upper case and without spaces

            string mappedValue;
            string keyToLookup = valueInCarrierFeed;

            if (keyToLookup != null)
            {
                keyToLookup = keyToLookup.Trim().ToUpper().Replace(" ", String.Empty);
            }

            if (keyToLookup == null || (resetInvalidValue && !mapping.ContainsKey(keyToLookup) && !mapping.Values.Contains(keyToLookup)))
            {
                keyToLookup = String.Empty;
            }
            if (mapping.Values.Contains(keyToLookup)) //note: if valueInCarrierFeed is already a mapped value, we do not need to do the lookup
            {
                mappedValue = keyToLookup;  //based on the assumption that mapped values should be upper case and without spaces in TPA Claims import specifications
            }
            else
            {
                mappedValue = mapping.ContainsKey(keyToLookup)? mapping[keyToLookup]: null;
            }

            if (mappedValue == null && !String.IsNullOrEmpty(valueInCarrierFeed)) //the String.IsNullOrEmpty check is required for the scenario where say ProviderState is not available in feed
            {
                throw new CXCException(new CXCExceptionContext { Comment = String.Concat("Unexpected Value For ", mappingEntity, " in Feed: ", valueInCarrierFeed) });
            }
            return mappedValue;

        }

    }
}
