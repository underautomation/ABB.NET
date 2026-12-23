MODULE EgmPathCorrection
    ! Path correction with Externally Guided Motion (EGM).
    ! The robot runs a line of the program. The PC sends the offset measured by a sensor mounted on
    ! the robot, and the controller moves the line sideways and in height. The speed along the line
    ! stays the one of the program.
    ! The line starts at the current position of the robot and goes along y of the work object:
    ! check that the way is free before the start.
    ! The PC must send a correction, 0 for example, before the program reaches EGMMoveL.
    ! Only for 6-axis robots.
    ! Load only one of the EGM example modules at a time: they use the same names.

    ! ---------- Connection settings ----------
    ! Name of the UDP Unicast device in the system parameters (topic Communication).
    ! It holds the IP address of the PC and the UDP port that the PC opens (6510 by default).
    CONST string egmDevice:="UCdevice";
    ! Name of the External Motion Interface Data (topic Motion). Path correction needs one with
    ! the parameter Level set to Path: create it, the instance "default" does not work here.
    CONST string egmProfile:="pathCorr";
    ! Longest time without an answer from the PC, in seconds
    CONST num egmCommTimeout:=2;

    ! ---------- Motion settings ----------
    ! Period of the corrections in milliseconds: multiples of 24
    CONST num egmSampleRate:=48;
    ! Length of the line in mm
    CONST num lineLength:=100;
    ! Speed on the line: 10 mm/s for the tool, 500 degrees/s at most for its rotation
    CONST speeddata lineSpeed:=[10,500,5000,1000];
    ! Tool that follows the line. The values are the ones of tool0: write the ones of your tool.
    PERS tooldata egmTool:=[TRUE,[[0,0,0],[1,0,0,0]],[0.001,[0,0,0.001],[1,0,0,0],0,0,0]];

    VAR egmident egmId;
    VAR robtarget startPos;

    PROC main()
        ! The position is read once: a new try after an error starts from the same point
        startPos:=CRobT(\Tool:=egmTool\WObj:=wobj0);
        WHILE NOT RunLine() DO
            WaitTime 1;
        ENDWHILE
        ! Back to the start point, without correction
        MoveL startPos,v50,fine,egmTool\WObj:=wobj0;
    ENDPROC

    ! Runs the line once. Returns FALSE when the PC did not answer.
    FUNC bool RunLine()
        ! Path correction starts from a fine point
        MoveL startPos,v50,fine,egmTool\WObj:=wobj0;

        ! Take an EGM identity and connect it to the PC.
        ! \APTR: the sensor measures at the tool. Use \LATR for a sensor that looks ahead.
        EGMReset egmId;
        EGMGetId egmId;
        EGMSetupUC ROB_1,egmId,egmProfile,egmDevice\PathCorr\APTR\CommTimeout:=egmCommTimeout;

        ! The corrections are given in the frame of the sensor, here the frame of the tool
        EGMActMove egmId,egmTool.tframe\SampleRate:=egmSampleRate;

        ! The controller adds the corrections of the PC during this move. It ends in a fine point.
        EGMMoveL egmId,Offs(startPos,0,lineLength,0),lineSpeed,fine,egmTool\WObj:=wobj0;

        EGMReset egmId;
        RETURN TRUE;
    ERROR
        IF ERRNO=ERR_UDPUC_COMM THEN
            ! The PC does not answer: stop the robot and forget the rest of the line
            TPWrite "EGM: no answer from the PC, new try";
            StopMove;
            ClearPath;
            StartMove;
            EGMReset egmId;
            RETURN FALSE;
        ENDIF
        ! Any other error stops the program with its message
        RAISE;
    ENDFUNC
ENDMODULE
