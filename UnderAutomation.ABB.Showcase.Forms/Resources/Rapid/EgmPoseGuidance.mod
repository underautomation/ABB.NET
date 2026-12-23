MODULE EgmPoseGuidance
    ! Pose guidance with Externally Guided Motion (EGM).
    ! The PC sends a position and an orientation of the tool at each cycle. The robot follows them.
    ! Both frames of EGMActPose are the identity in the work object: the PC sends and receives the
    ! pose of the tool in this work object.
    ! Start away from a singularity (axis 5 near 0 for example): the guidance stops there with an
    ! error.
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
    ! Highest speed of each axis in degrees/s, also in pose guidance. Without this value the
    ! controller takes 1 degree/s and the robot hardly moves. Raise it step by step.
    CONST num egmMaxSpeed:=20;
    ! Largest distance of each axis from the start position, in degrees
    CONST num egmMaxDistance:=45;
    ! The tool is on its target when the differences are inside these windows, in mm and degrees
    CONST egm_minmax egmLinWindow:=[-0.1,0.1];
    CONST egm_minmax egmRotWindow:=[-0.1,0.1];
    ! The guidance ends when the tool has been on its target for this time, in seconds
    CONST num egmHoldTime:=60;

    ! Identity: position 0, no rotation
    CONST pose egmNoOffset:=[[0,0,0],[1,0,0,0]];

    VAR egmident egmId;

    PROC main()
        WHILE TRUE DO
            GuidePose;
        ENDWHILE
    ENDPROC

    PROC GuidePose()
        VAR robtarget startPos;

        ! EGM starts from a fine point, and the robot must have run a Move instruction since the
        ! start of the controller. This move goes to the current position, so nothing moves.
        ! Replace tool0 and wobj0 by your tool and work object, everywhere in this routine.
        startPos:=CRobT(\Tool:=tool0\WObj:=wobj0);
        MoveL startPos,v100,fine,tool0\WObj:=wobj0;

        ! Take an EGM identity and connect it to the PC
        EGMReset egmId;
        EGMGetId egmId;
        EGMSetupUC ROB_1,egmId,egmProfile,egmDevice\Pose\CommTimeout:=egmCommTimeout;

        EGMActPose egmId\Tool:=tool0\WObj:=wobj0,
            egmNoOffset,EGM_FRAME_WOBJ,egmNoOffset,EGM_FRAME_WOBJ
            \x:=egmLinWindow\y:=egmLinWindow\z:=egmLinWindow
            \rx:=egmRotWindow\ry:=egmRotWindow\rz:=egmRotWindow
            \SampleRate:=egmSampleRate
            \MaxPosDeviation:=egmMaxDistance\MaxSpeedDeviation:=egmMaxSpeed;

        ! The tool follows the PC during this instruction, in position and in orientation.
        ! EGM_STOP_HOLD: at the end the robot stays where it is.
        EGMRunPose egmId,EGM_STOP_HOLD\x\y\z\rx\ry\rz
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
