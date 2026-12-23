MODULE EgmPositionStream
    ! Position stream with Externally Guided Motion (EGM).
    ! The controller sends the position of the robot to the PC at each cycle, while the program
    ! runs its normal moves. The PC only listens, it does not move the robot.
    ! The program turns axis 1 by a few degrees around its current position: check that the way is
    ! free, then replace these moves by your own program.
    ! The tool and the load cannot change while the stream is active.
    ! Load only one of the EGM example modules at a time: they use the same names.

    ! ---------- Connection settings ----------
    ! Name of the UDP Unicast device in the system parameters (topic Communication).
    ! It holds the IP address of the PC and the UDP port that the PC opens (6510 by default).
    CONST string egmDevice:="UCdevice";
    ! Name of the External Motion Interface Data (topic Motion). "default" always exists.
    CONST string egmProfile:="default";

    ! ---------- Stream and motion settings ----------
    ! Period of the messages in milliseconds: 4, 8, 12, 16...
    CONST num egmSampleRate:=4;
    ! Rotation of axis 1 in degrees, and number of moves forward and back
    CONST num turnAngle:=5;
    CONST num turnCount:=10;

    VAR egmident egmId;

    PROC main()
        VAR jointtarget startPos;
        VAR jointtarget endPos;

        startPos:=CJointT();
        endPos:=startPos;
        endPos.robax.rax_1:=endPos.robax.rax_1+turnAngle;

        ! Take an EGM identity and connect it to the PC. \Joint or \Pose is required by
        ! EGMSetupUC, also when the PC only listens.
        EGMReset egmId;
        EGMGetId egmId;
        EGMSetupUC ROB_1,egmId,egmProfile,egmDevice\Joint;

        ! The messages start here and go on until EGMStreamStop
        EGMStreamStart egmId\SampleRate:=egmSampleRate;

        FOR i FROM 1 TO turnCount DO
            MoveAbsJ endPos\NoEOffs,v50,fine,tool0;
            MoveAbsJ startPos\NoEOffs,v50,fine,tool0;
        ENDFOR

        EGMStreamStop egmId;
        EGMReset egmId;
    ERROR
        IF ERRNO=ERR_UDPUC_COMM THEN
            ! The controller cannot send to the PC: stop the robot, free the identity and end the
            ! program. Start it again from main when the PC is ready.
            TPWrite "EGM: communication error with the PC";
            StopMove;
            ClearPath;
            StartMove;
            EGMReset egmId;
            EXIT;
        ENDIF
        ! Any other error stops the program with its message
        RAISE;
    ENDPROC
ENDMODULE
