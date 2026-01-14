////////////////////////////////////////////////////////////////////////////////
// Module       : ViewModel
//
// Description  : Partial class for interfacing to the videoOCR DLL
//				  
//
// Version      : 1.0
//
////////////////////////////////////////////////////////////////////////////////
//
// Revision History 
//
// Version    Date      Author      Description
//
//   1.0    19/07/12    G Coutts     Created.
//
////////////////////////////////////////////////////////////////////////////////
using System;
using System.Drawing ;
using System.Text;
using System.Runtime.InteropServices;

namespace EIDAutoPoppulate
{
    public partial class AccessIDViewModel
    {

        private MainForm frontend;

        // Delegate definitions
        private delegate void updateTextBox(string text) ;
        private delegate void updateDisplayMrz(int status) ;       
        private delegate void updatedReaderButtonStatus(bool enableReader, bool disableReader) ;
        private delegate void disableButtons();
        private delegate void msrDelegate(ref UInt32 Parameter, [MarshalAs(UnmanagedType.LPStr)] StringBuilder data, int dataSize) ;
        private delegate void msrConnectionDelegate(ref UInt32 Parameter, bool connectionStatus) ;

        public delegate void HandleData();

        public HandleData HandleReadData;


        // Callback delegates
        private msrDelegate msrData ;
        private msrConnectionDelegate msrDataConnection ;

        ////////////////////////////////////////////////////////////////////////
        // Function name   : ViewModel
        // Description     : Constructor
        //                 : 
        // Return type     : 
        // Argument        : Frontend - Form Class
        ////////////////////////////////////////////////////////////////////////
        public AccessIDViewModel(MainForm fe)
        {

            try
            {
                // Get Form class as we need to update when data arrives
                frontend = fe;

                // create the delegates for the callback functions
                msrData = new msrDelegate(msrCallback);
                msrDataConnection = new msrConnectionDelegate(msrConnectionCallback);
            }
            catch(Exception ex)
            {

            }

        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : initialiseReader
        // Description     : Intialise scanner for reading. 
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void initialiseReader()
        {
            try
            {

                UInt32 Val = 0;
                initialiseMsr(true);

                // register image and MRZ callback functions
                registerMSRCallback(msrData, ref Val);
                registerMSRConnectionCallback(msrDataConnection, ref Val);

                //frontend.Text = getDeviceName();
            }
            catch(Exception ex)
            {

            }
          
        }




        ////////////////////////////////////////////////////////////////////////
        // Function name   : startMsr
        // Description     : enables MSR for reading. 
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void startMsr()
        {
            try
            {
                Boolean status = enableMSR();
            }
            catch(Exception ex)
            {

            }
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : stopMsr
        // Description     : disbale MSR.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void stopMsr()
        {
            try
            {
                Boolean status = disableMSR();
            }
            catch(Exception ex)
            {

            }

        }



//////////////////////////////////////////////////////////////////////////////////
//
//       Defines the delgate functions used be invoke function of control
//                    
//////////////////////////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTextBox
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner  
        //////////////////////////////////////////////////////////////////////// 
        private void updateDialogName(string text)
        {
           //  frontend.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDataType
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner  
        //////////////////////////////////////////////////////////////////////// 
        private void updateDataType(string text)
        {
           // frontend.dataType.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTrackOne
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateTrackOne(string text)
        {
           // frontend.lineOneData.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTrackTwo
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateTrackTwo(string text)
        {
         //   frontend.lineTwoData.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateTrackThree
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateTrackThree(string text)
        {
            //frontend.lineThreeData.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateAccountNumber
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateAccountNumber(string text)
        {
            //frontend.accountNumber.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateCardHolder
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateCardHolder(string text)
        {
            //frontend.cardHolder.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateExpiryDate
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateExpiryDate(string text)
        {
            //frontend.expiryDate.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateServiceCode
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateServiceCode(string text)
        {
            //frontend.serviceCode.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updatePvv
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updatePvv(string text)
        {
            //frontend.pVV.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDiscretionaryData
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - track data from the scanner 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDiscretionaryData(string text)
        {
            //frontend.discretionaryData.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDocumentType
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Document Type
        //////////////////////////////////////////////////////////////////////// 
        private void updateDocumentType(string text)
        {
            //frontend.mrzType.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDocumentNumber
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Document Number
        //////////////////////////////////////////////////////////////////////// 
        private void updateDocumentNumber(string text)
        {
            //frontend.mrzDocumentNumber.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateFirstName
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - First Name
        //////////////////////////////////////////////////////////////////////// 
        private void updateFirstName(string text)
        {
            //frontend.mrzFirstName.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateLastName
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateLastName(string text)
        {
            //frontend.mrzLastName.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDOB
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDOB(string text)
        {
            //frontend.mrzDOB.Text = text;
        }


        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDOE
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDOE(string text)
        {
           // frontend.mrzDOE.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateIssuingState
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateIssuingState(string text)
        {
            //frontend.mrzIssuingState.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateNationality
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateNationality(string text)
        {
            //frontend.mrzNationality.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateGender
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateGender(string text)
        {
            //frontend.mrzGender.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateOptionalDataOne
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateOptionalDataOne(string text)
        {
            //frontend.mrzOptionalOne.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateOptionalDataOne
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the Text box from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateOptionalDataTwo(string text)
        {
            //frontend.mrzOptionalTwo.Text = text;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updateDisplayMRZStatus
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to update the display status from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updateDisplayMRZStatus(int status)
        {
            //frontend.displayMRZStatus(status);
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updatedClearMRZStatus
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to hide the status from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updatedHideMRZStatus(int status)
        {
           // frontend.hideMRZStatus() ;
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : updatedClearMRZStatus
        // Description     : Ths functions is run in the same thread as the UI.
        //                   Allows us to hide the status from the callback function.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : string         - Last Name 
        //////////////////////////////////////////////////////////////////////// 
        private void updatedButtonStatus(bool enableReader,bool disableReader)
        {
            //frontend.changeReaderButtonState(enableReader,disableReader) ;
        }



        ////////////////////////////////////////////////////////////////////////
        // Function name   : msrDataDisplay
        // Description     : Display all the MSR data in the frontend , when available
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        private void msrDataDisplay()
        {
            //string trackOne = getTrackOneData();
            //frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), trackOne);

            //string trackTwo = getTrackTwoData();
            //frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), trackTwo);

            //string trackThree = getTrackThreeData();
            //frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), trackThree);

            //string accountNumber = getAccountNumber();
            //frontend.accountNumber.Invoke(new updateTextBox(updateAccountNumber), accountNumber);

            //string cardHolder = getCardHolder();
            //frontend.cardHolder.Invoke(new updateTextBox(updateCardHolder), cardHolder);

            //string expiryDate = getExpiryDate();
            //frontend.expiryDate.Invoke(new updateTextBox(updateExpiryDate), expiryDate);

            //string serviceCode = getServiceCode();
            //frontend.serviceCode.Invoke(new updateTextBox(updateServiceCode), serviceCode);

            //string pvv = getPvv();
            //frontend.pVV.Invoke(new updateTextBox(updatePvv), pvv);

            //string discretionaryData = getDiscretionaryData();
            //frontend.discretionaryData.Invoke(new updateTextBox(updateDiscretionaryData), discretionaryData);
        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : mrzDataDisplay
        // Description     : Display all the MRZ data in the front end. when available
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 



        private void mrzDataDisplay()
        {
            try
            {
                string trackOne = getLineOneData();
                //  frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), trackOne);

                string trackTwo = getLineTwoData();
                //  frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), trackTwo);

                string trackThree = getLineThreeData();
                // frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), trackThree);
            if(frontend==null)
                {

                }
                frontend.idtype = getDocumentType();
                //   frontend.mrzType.Invoke(new updateTextBox(updateDocumentType), documentType) ;

                frontend.docnumber = getDocumentNumber();
                //  frontend.mrzDocumentNumber.Invoke(new updateTextBox(updateDocumentNumber), documentNumber);

                frontend.firstname = getFirstName().TrimEnd(new char[1] { ' ' });
                //  frontend.mrzFirstName.Invoke(new updateTextBox(updateFirstName), firstName);

                frontend.lastname = getLastName().TrimEnd(new char[1] { ' ' });
                //   frontend.mrzLastName.Invoke(new updateTextBox(updateLastName), lastName);

                frontend.dob = getDateOfBirth().TrimEnd(new char[1] { ' ' });
                // frontend.mrzDOB.Invoke(new updateTextBox(updateDOB), dateOfBirth);

                frontend.dateofexpiry = getDateOfExpiry().TrimEnd(new char[1] { ' ' });
                //  frontend.mrzDOE.Invoke(new updateTextBox(updateDOE), dateOfExpiry);

                frontend.issuingState = getIssuingState().TrimEnd(new char[1] { ' ' });
                // frontend.mrzIssuingState.Invoke(new updateTextBox(updateIssuingState), issuingState);

                frontend.nationality = getNationality().TrimEnd(new char[1] { ' ' });
                //  frontend.mrzNationality.Invoke(new updateTextBox(updateNationality), nationality);

                frontend.sex = getGender().TrimEnd(new char[1] { ' ' });
                //frontend.mrzGender.Invoke(new updateTextBox(updateGender), gender);

                string optionalDataOne = getOptionalDataOne();
                // frontend.mrzOptionalOne.Invoke(new updateTextBox(updateOptionalDataOne), optionalDataOne);

                string optionalDataTwo = getOptionalDataTwo();
                //  frontend.mrzOptionalTwo.Invoke(new updateTextBox(updateOptionalDataTwo), optionalDataTwo);

                int failureStatus = getMrzFailureStatus();
                //  frontend.Invoke( new updateDisplayMrz(updateDisplayMRZStatus),failureStatus) ;
            }
            catch(Exception ex)
            {

            }

        }




        ////////////////////////////////////////////////////////////////////////
        // Function name   : clearDataDisplay
        // Description     : Clear  all data from the front end display
        //					
        //                 : 
        // Return type     : void 
        // Argument        : 
        //////////////////////////////////////////////////////////////////////// 
        public void clearDataDisplay()
        {

            //// Common display
            //frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), "");
            //frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), "");
            //frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), "");

            //frontend.dataType.Invoke(new updateTextBox(updateDataType), "");

            ////  Clear MSR display
            //frontend.lineOneData.Invoke(new updateTextBox(updateTrackOne), "");
            //frontend.lineTwoData.Invoke(new updateTextBox(updateTrackTwo), "");
            //frontend.lineThreeData.Invoke(new updateTextBox(updateTrackThree), "");
            //frontend.accountNumber.Invoke(new updateTextBox(updateAccountNumber), "");
            //frontend.cardHolder.Invoke(new updateTextBox(updateCardHolder), "");
            //frontend.expiryDate.Invoke(new updateTextBox(updateExpiryDate), "");
            //frontend.serviceCode.Invoke(new updateTextBox(updateServiceCode), "");
            //frontend.pVV.Invoke(new updateTextBox(updatePvv), "");
            //frontend.discretionaryData.Invoke(new updateTextBox(updateDiscretionaryData), "");

            //  Clear MRZ display
            //frontend.mrzType.Invoke(new updateTextBox(updateDocumentType), "");
            //frontend.mrzDocumentNumber.Invoke(new updateTextBox(updateDocumentNumber), "");
            //frontend.mrzFirstName.Invoke(new updateTextBox(updateFirstName), "");
            //frontend.mrzLastName.Invoke(new updateTextBox(updateLastName), "");
            //frontend.mrzDOB.Invoke(new updateTextBox(updateDOB), "");
            //frontend.mrzDOE.Invoke(new updateTextBox(updateDOE), "");
            //frontend.mrzIssuingState.Invoke(new updateTextBox(updateIssuingState), "");
            //frontend.mrzNationality.Invoke(new updateTextBox(updateNationality), "");
            //frontend.mrzGender.Invoke(new updateTextBox(updateGender), "");
            //frontend.mrzOptionalOne.Invoke(new updateTextBox(updateOptionalDataOne), "");
            //frontend.mrzOptionalTwo.Invoke(new updateTextBox(updateOptionalDataTwo), "");
        }


//////////////////////////////////////////////////////////////////////////////////
//
//                  Define callback functions
//                    
//////////////////////////////////////////////////////////////////////////////////

        ////////////////////////////////////////////////////////////////////////
        // Function name   : msrConnectionCallback
        // Description     : This functions is registered as a callback. It is run by the
        //                   msr dll when a unit is connected/disconnected
        //					
        //                 : 
        // Return type     : void 
        // Argument        : ref UInt32  - paramter registered by user.
        //                 : bool        - Connection status
        //////////////////////////////////////////////////////////////////////// 
        private void msrConnectionCallback(ref UInt32 Parameter, bool connectionStatus)
        {
            try
            {
                string deviceName;

                if (connectionStatus == true)
                {
                    deviceName = getDeviceName();
                    //   frontend.Invoke(new updatedReaderButtonStatus(updatedButtonStatus), false, true);
                    msrData = new msrDelegate(msrCallback);
                }
                else
                {
                    deviceName = "";
                    this.clearDataDisplay();
                    //frontend.Invoke(new updateDisplayMrz(updatedHideMRZStatus), 0);
                    //frontend.Invoke(new updatedReaderButtonStatus(updatedButtonStatus), false, false);
                }
            }
            catch(Exception ex)
            {

            }

           // frontend.Invoke(new updateTextBox(updateDialogName), deviceName);

        }

        ////////////////////////////////////////////////////////////////////////
        // Function name   : msrCallback
        // Description     : Ths functions is registered as a callback. It is run by the
        //                   msr dll when data is available.
        //					
        //                 : 
        // Return type     : void 
        // Argument        : ref UInt32        - paramter registered by user.
        //                 : StringBuilder     - data pointer
        //                 : int               - data size 
        //////////////////////////////////////////////////////////////////////// 
        private void msrCallback(ref UInt32 Parameter, [MarshalAs(UnmanagedType.LPStr)] StringBuilder data, int dataSize)            
       {
            try
            {
                PacketType currentPacket = getPacketType();

                this.clearDataDisplay();

                // frontend.Invoke(new updateDisplayMrz(updatedHideMRZStatus), 0);

                // Make sure the text box update is running in the same thread as the form ;
                // frontend.dataType.Invoke(new updateTextBox(updateDataType), currentPacket.ToString());

                if (currentPacket == PacketType.MRZ)
                {
                    this.mrzDataDisplay();
                    HandleReadData();
                }
                else
                {
                    this.msrDataDisplay();
                }
            }
            catch(Exception ex)
            { }
        }

    }

}
