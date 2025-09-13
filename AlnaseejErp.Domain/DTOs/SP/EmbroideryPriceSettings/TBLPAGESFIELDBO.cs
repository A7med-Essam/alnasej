using System;
using System.Collections;

namespace MgateCMS.BusinessObjects.Admin
{
    [Serializable]
    public class TBLPAGESFIELDBO
    {
        public TBLPAGESFIELDBO()
        {

        }

        public TBLPAGESFIELDBO(TBLPAGESFIELDBO ObjTBLPAGESFIELDBO)
        {
            this.ID = ObjTBLPAGESFIELDBO.ID;
            this.HEADID = ObjTBLPAGESFIELDBO.HEADID;
            this.TEXTNAME = ObjTBLPAGESFIELDBO.TEXTNAME;
            this.TEXTNAMEA = ObjTBLPAGESFIELDBO.TEXTNAMEA;
            this.TEXTNAMECODE = ObjTBLPAGESFIELDBO.TEXTNAMECODE;
            this.TYPEOBJECT = ObjTBLPAGESFIELDBO.TYPEOBJECT;
            this.STATUS = ObjTBLPAGESFIELDBO.STATUS;
            this.RADLABELNAMECODE = ObjTBLPAGESFIELDBO.RADLABELNAMECODE;
        }

        /// <summary>
        /// Summary description for TBLPAGESFIELDBO
        /// </summary>
        #region Private Variables
        private Int32 _ID;
        private Int32 _HEADID;
        private String _TEXTNAME;
        private String _TEXTNAMEA;
        private String _TEXTNAMECODE;
        private String _TYPEOBJECT;
        private Int32 _STATUS;
        private String _RADLABELNAMECODE;
        #endregion

        #region Public Search Variables
        public Boolean SearchID = false;
        public Boolean SearchHEADID = false;
        public Boolean SearchTEXTNAME = false;
        public Boolean SearchTEXTNAMEA = false;
        public Boolean SearchTEXTNAMECODE = false;
        public Boolean SearchTYPEOBJECT = false;
        public Boolean SearchSTATUS = false;
        public Boolean SearchRADLABELNAMECODE = false;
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
        public Int32 HEADID
        {
            get
            {
                return _HEADID;
            }
            set
            {
                _HEADID = value;
            }
        }
        public String TEXTNAME
        {
            get
            {
                return _TEXTNAME;
            }
            set
            {
                _TEXTNAME = value;
            }
        }
        public String TEXTNAMEA
        {
            get
            {
                return _TEXTNAMEA;
            }
            set
            {
                _TEXTNAMEA = value;
            }
        }
        public String TEXTNAMECODE
        {
            get
            {
                return _TEXTNAMECODE;
            }
            set
            {
                _TEXTNAMECODE = value;
            }
        }
        public String TYPEOBJECT
        {
            get
            {
                return _TYPEOBJECT;
            }
            set
            {
                _TYPEOBJECT = value;
            }
        }
        public Int32 STATUS
        {
            get
            {
                return _STATUS;
            }
            set
            {
                _STATUS = value;
            }
        }
        public String RADLABELNAMECODE
        {
            get
            {
                return _RADLABELNAMECODE;
            }
            set
            {
                _RADLABELNAMECODE = value;
            }
        }
        #endregion
    }
}