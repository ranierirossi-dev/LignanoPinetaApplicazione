;#DropDB DrBeachBackOfficeEasyTest

#Application DrBeachBackOfficeWin
#Application DrBeachBackOfficeWeb
#IfDef DrBeachBackOfficeWin

*Action About...
 
*Action OK

#EndIf

#IfDef DrBeachBackOfficeWeb
!Action Navigation(My Details)
#EndIf
