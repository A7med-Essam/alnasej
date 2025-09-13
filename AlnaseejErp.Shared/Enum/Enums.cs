using System;

namespace AlnaseejErp.Shared.Enum
{
    public enum ItemTypes
    {
        CustomMade = 1,
        ReadyMade = 2,
        RAWMaterial = 3,
        Accessories = 4,
        ThobeAccessories = 5,
        ThobeLogos = 6,
        Others = 7
    }
    [Flags]
    public enum Language
    {
        En = 0,
        Ar = 1
    }

    public enum MeasurementTypesEnum
    {
        Thobe = 6,
        Sedary = 8,
        Serwal = 7
    }

    public enum ModelTypeEnum
    {
        CuffType = 1,
        SidePocketType = 2,
        TaktakType = 3,
        SleeveType = 4,
        collarType = 5,
        SleevesJabzourType = 6,
        //KabakType = 7, // kabak is the same with Cuff
        TatreezType = 8,
        JabzourType = 6,
        //SleevesJabzourType = 7,
        Taktak = 8,
        KabakType = 9,
        //TatreezType = 10,
    }
    /// <summary>
    /// is The Model Component Type Options
    /// </summary>
    public static class ModelTypeDetailsStaticClass
    {
        public static readonly int CuffTypeId = (int)ModelTypeEnum.CuffType;
        /// <summary>
        /// is The Model Component CuffType Options
        /// </summary>
        /// 
        public enum CuffTypesEnum
        {
            NoCuff = 1,
            CuffSquare = 2,
            CuffCut = 3,
            CuffRound = 4,
            CuffDoublSequare = 5,
        }

        public static readonly int SidePocketTypeId = (int)ModelTypeEnum.SidePocketType;
        /// <summary>
        /// is The Model Component SidePocketType Options
        /// </summary>
        public enum SidePocketTypesEnum
        {
            NoSidePocket = 6,
            SidePocket = 7,
            SidePocketHidden = 8,
            SidePocketWithSquareJabzour = 9,
            SidePocketWithSplenderJabzour = 10,
            SidePocketWithRoundJabzour = 11,
            SidePocketHiddenWithSquareJabzour = 12,
            SidePocketHiddenWithSplenderJabzour = 13,
            SidePocketHiddenWithRoundJabzour = 14,
            SidePocketEmaratiAndPakistani = 15,
            SidePocketHiddenKuwaitiRound = 16,
            SidePocketKuwaitiRound = 17,
            SidePocketKuwaitiSquare = 18,
            SidePocketKuwaitiSplit = 19,
        }
        public static readonly int TaktakTypeId = (int)ModelTypeEnum.TaktakType;
        /// <summary>
        /// is The Model Component TaktakType Options
        /// </summary>
        public enum TaktakTypesEnum
        {
            NoTaktak = 20,
            TaktakButton = 21,
            TaktakWithButton = 22,
            TaktakWithoutButton = 23,
            TaktakTarkeba = 24
        }

        public static readonly int SleeveTypeId = (int)ModelTypeEnum.SleeveType;
        /// <summary>
        /// is The Model Component SleeveType Options
        /// </summary>
        public enum SleeveTypesEnum
        {
            SleeveSada = 25,
            SleeveKabakSadawithSlit = 26,
            SleeveKabakwithSlitwithoutPleat = 27,
            SleeveKabakwithSlit1Pleat = 44,
            SleeveKabakwithSlit2Pleat = 45,
            SleeveShirtwithoutPleat = 46,
            SleeveShirtwith1Pleat = 47,
            SleeveShirtwith2Pleat = 34,
        }

        public static readonly int CollarTypeId = (int)ModelTypeEnum.collarType;
        /// <summary>
        /// is The Model Component collarType Options
        /// </summary>
        public enum collarTypesEnum
        {
            NoCollar = 28,
            CollarSquare = 29,
            CollarRound = 48,
            CollarCut = 49,
            CollarGallabRound = 50,
            GallabFrench = 51,
            ChinesOpenSquare = 52,
            ChinesOpenRound = 53,
            ChinesOpenCut = 54,
            ChinesCloseSquare = 55,
            ChinesCloseRound = 56,
            ChinesCloseCut = 57,
            OmaniCloseCut = 58,//ياقة عمانى 1
            EgyptianCloseCut = 59,//ياقة مصري
        }

        public static readonly int SleevesJabzourTypeId = (int)ModelTypeEnum.SleevesJabzourType;
        /// <summary>
        /// is The Model Component SleevesJabzourType Options
        /// </summary>
        public enum SleevesJabzourTypesEnum
        {
            NoSleevesJabzour = 30,
            JabzourSlitSplender = 31,
            JabzourSlitSquare = 32,
            JabzourSlitRound = 33,
        }

        //public static readonly int KabakTypeId = (int)ModelTypeEnum.KabakType;
        ///// <summary>
        ///// is The Model Component KabakType Options
        ///// </summary>
        //public enum KabakTypesEnum
        //{
        //    NoCuff = 35,
        //    KabakSqaure = 36,//كبك مربع
        //    Kabakbeveled = 37,// كبك مشطوف
        //    KabakRound = 38,//كبك مدور
        //    KabakDoubleFiber = 39,// دبل قماش
        //}

        public static readonly int TatreezTypeId = (int)ModelTypeEnum.TatreezType;
        /// <summary>
        /// is The Model Component TatreezType Options
        /// </summary>
        public enum TatreezTypesEnum
        {
            NOTatreez = 40,
            TatreesNumber303 = 41,
            TatreesNumber105 = 43,
        }



    }




    /// <summary>
    /// Is The  Model Component Size
    /// </summary>
    public enum ManItemPropertyEnum
    {
        Collar_Width = 1,
        Thobe_Arm_Hole = 2,
        S_Sada_Length = 3,
        Elbow_Width = 4,
        Front_Lenght = 5,
        Back_Lenght = 6,
        Jabzour_Width = 7,
        Kabak_Round = 8,
        Sada_Width = 9,
        B_Folding_Width = 10,
        Thobe_Bottom = 11,
        Front_Chest = 12,
        Thobe_Hips = 13,
        Thobe_Waist = 14,
        Full_Chest = 15,
        Collar = 16,
        Thobe_Shoulder = 17,
        Pocket_Hieght = 18,
        Sada_Round = 19,
        Jabzour_Length = 20,
        Kabak_Width = 21,
        Down_Shoulder = 22,
        Gallab = 23,
        Kaback_Length = 24,
        Gallab_Width = 25,
        Sedery_Front_length = 31
    }

    [Flags]
    public enum XmlTypeEnum : sbyte
    {
        clutter = 1,
        plotter = 2
    }
    public enum SuccessMessages
    {
        Msg_Created = 1,
        Msg_Success = 2,
        Msg_posted = 3
    }
    public enum ErrorMessages
    {
        Failed = 5001,
        UnAuth = 5002,
        Error_Updating = 5003,
        Error_Saving = 5004,
        Password_Miss_match = 5005,
        Error_Deleting_Data = 5006,
        Invalid_Data = 5007,
        Error_Posting_SalesOrder = 5008,
        Ivalid_file_Attachment = 5009,
        Invalid_Login = 5010,
        ErrorUpdateReceiveOrder = 5011,
        Erorr_in_prices = 5012,
        Error_Prepaid = 5013,
        Error_NotFound_Order = 5014,
        Erorr_posted_Befor = 5015,
        Error_notRequestedSizeUPdate = 5016,
        Error_UpdateReceiveOrder = 5020,
        Incorrect_vat = 5021,
        Incorrect_TotalPrice = 5022,
        Invalide_NetValue = 5023,
        Incorrect_Discount = 5024,
        Error_AddReceiveOrder = 5030,
        Cant_Export_File = 5031,
        ZeroQuantitiy = 5032,
        CashInvoiceTypeError = 5033,
        Error_Posting = 5034,
        Error_While_Getting_Data = 5035,
        Not_Enough_Balance = 5036,
        Error_In_Sizes = 5037,
        JournalEntries_invalid_count = 5038,
        CostCenter_missing = 5039,
        Duplicate_journal_account = 5040,
        Journal_invalid_debit_credit = 5041,
        Invalid_journalType = 5042,
        Invalid_journalDtlAmount = 5043,
        Invalid_Account = 5044,
    }

    public enum TransINTypesEnum
    {
        StockOpeningBalance = 0,
        CreditPurchaseInvoice = 32,
        CashPurchaseInvoice = 35
    }
}
