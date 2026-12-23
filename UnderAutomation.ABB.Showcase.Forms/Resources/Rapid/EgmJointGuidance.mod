MODULE EgmJointGuidance
    ! Joint guidance with Externally Guided Motion (EGM).
    ! The PC sends a joint target at each cycle, and the robot follows it.
    ! The guidance starts from the current position of the robot. It starts again by itself
    ! when it ends or when the PC goes away, until the program is stopped.
    ! Load only one of the EGM example modules at a time: they use the same names.

    ! ---------- Connection settings ----------
    ! Name of the UDP Unicast device in the system parameters (topic Communication).
    ! It holds the IP address of the PC and the UDP port that the PC opens (6510 by default).
    CONST string egmDevice:="UCdevice";
    ! Name of the External Motion Interface Data (topic Motion). "default" always exists.
    CONST string egmProfile:="default";
    ! Longest time without an answer from the PC, in seconds
    CONST num egmCommTimeout:=2;

    ! ---------- Motion settings ----------
    ! Period of the messages in milliseconds: 4, 8, 12, 16...
    CONST num egmSampleRate:=4;
    ! Highest speed of each axis in degrees/s. Without this value the controller takes
    ! 1 degree/s and the robot hardly moves. Raise it step by step.
    CONST num egmMaxSpeed:=20;
    ! Largest distance of each axis from the start position, in degrees
    CONST num egmMaxDistance:=45;
    ! An axis is on its target when the difference is inside this window, in degrees
    CONST egm_minmax egmWindow:=[-0.1,0.1];
    ! The guidance ends when all the axes have been on their target for this time, in seconds
    CONST num egmHoldTime:=60;

    VAR egmident egmId;

    PROC main()
        WHILE TRUE DO
            GuideJoints;
        ENDWHILE
    ENDPROC

    PROC GuideJoints()
        VAR jointtarget startPos;

        ! EGM starts from a fine point, and the robot must have run a Move instruction since the
        ! start of the controller. This move goes to the current position, so nothing moves.
        startPos:=CJointT();
        MoveAbsJ startPos\NoEOffs,v100,fine,tool0;

        ! Take an EGM identity and connect it to the PC
        EGMReset egmId;
        EGMGetId egmId;
        EGMSetupUC ROB_1,egmId,egmProfile,egmDevice\Joint\CommTimeout:=egmCommTimeout;

        ! Replace tool0 by the tool on the robot: its load is used by the motion control
        EGMActJoint egmId\Tool:=tool0\WObj:=wobj0
            \J1:=egmWindow\J2:=egmWindow\J3:=egmWindow
            \J4:=egmWindow\J5:=egmWindow\J6:=egmWindow
            \SampleRate:=egmSampleRate
            \MaxPosDeviation:=egmMaxDistance\MaxSpeedDeviation:=egmMaxSpeed;

        ! The robot follows the PC during this instruction, on the six axes.
        ! EGM_STOP_HOLD: at the end the robot stays where it is.
        EGMRunJoint egmId,EGM_STOP_HOLD\J1\J2\J3\J4\J5\J6
            \CondTime:=egmHoldTime\RampInTime:=0.5;

        EGMReset egmId;
    ERROR
        IF ERRNO=ERR_UDPUC_COMM THEN
            ! The PC does not answer. The robot is stopped: free the identity, then try again.
            TPWrite "EGM: no answer from the PC, new try";
            EGMReset egmId;
            WaitTime 1;
            RETURN;
        ENDIF
        ! Any other error stops the program with its message
        RAISE;
    ENDPROC
ENDMODULE
