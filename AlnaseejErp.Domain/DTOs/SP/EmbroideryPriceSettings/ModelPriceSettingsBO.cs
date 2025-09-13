using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class ModelPriceSettingsBO
    {

        public ModelPriceSettingsBO()
        {

        }

        public ModelPriceSettingsBO(ModelPriceSettingsBO ObjModelPriceSettingsBO)
        {
            this.ID = ObjModelPriceSettingsBO.ID;
            this.Qunatity = ObjModelPriceSettingsBO.Qunatity;
            this.PricePercent = ObjModelPriceSettingsBO.PricePercent;
        }

        /// <summary>
        /// Summary description for ModelPriceSettingsBO
        /// </summary>
        #region Private Variables
        private Int32 _ID;
        private Int32 _Qunatity;
        private Int32 _PricePercent;
        #endregion

        #region Public Search Variables
        public Boolean SearchID = false;
        public Boolean SearchQunatity = false;
        public Boolean SearchPricePercent = false;
        public Int32 SearchTopX = 0;
        #endregion

        #region Public Properties
        public Int32 ID
        {
            get
            {
                return _ID;
            }
            set
            {
                _ID = value;
            }
        }
        public Int32 Qunatity
        {
            get
            {
                return _Qunatity;
            }
            set
            {
                _Qunatity = value;
            }
        }
        public Int32 PricePercent
        {
            get
            {
                return _PricePercent;
            }
            set
            {
                _PricePercent = value;
            }
        }
        #endregion
    }
}
