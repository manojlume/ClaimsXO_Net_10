if errorlevel 1 goto gdierror1

rem clean up CXCHtmlToPdfConverter workarea
move /Y utilities\CXCHtmlToPdfConverter\in\*.html utilities\CXCHtmlToPdfConverter\in\hold
move /Y utilities\CXCHtmlToPdfConverter\out\*.pdf utilities\CXCHtmlToPdfConverter\out\hold



rem generate pdf
copy  \ftp\cxc\staging\GDI\out\faxes\*.html \cxc\utilities\CXCHtmlToPdfConverter\in
cd \cxc\utilities\CXCHtmlToPdfConverter
CXCHtmlToPdfConverter.exe
cd \cxc
copy  utilities\CXCHtmlToPdfConverter\out\*.pdf \ftp\cxc\staging\GDI\out\faxes
copy  utilities\CXCHtmlToPdfConverter\out\*.pdf \ftp\GDI\fromcxc\payments

rem clean up CXCHtmlToPdfConverter workarea
del /Q   utilities\CXCHtmlToPdfConverter\in\*.html
del /Q   utilities\CXCHtmlToPdfConverter\out\*.pdf

goto gdiend


: gdierror1
cd \cxc
rem \bin\sendEmail.exe -f alerts@cxcnetwork.com  -t alerts@cxcnetwork.com -u "Problem generating pdf files for GDI" -m "Problem generating pdf files for GDI" -s email-smtp.us-east-1.amazonaws.com:587 -xu AKIAIMBVIJNHT6VQN4VA -xp ArFbvt4Wmb+1L20FZ94fz0XA0biN4Y0p3wYUVN0ljVna -o tls=yes

: gdiend