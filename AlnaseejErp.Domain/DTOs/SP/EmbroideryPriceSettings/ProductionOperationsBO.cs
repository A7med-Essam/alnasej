using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class ProductionOperationsBO
    {

        /// <summary>
        /// Summary description for ProductionOperationsBO
        /// </summary>
        #region Private Variables
        private Int32 _ID;
        private String _Name;

        #endregion

        #region Public Search Variables
        public Boolean SearchID = false;
        public Boolean SearchName = false;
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
        public String Name
        {
            get
            {
                return _Name;
            }
            set
            {
                _Name = value;
            }
        }

        #endregion

    }
}
