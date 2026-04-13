export interface AppointmentSettingResponse {
  startTimeSG: string
  intervalMins: number
  timeslotNumber: number
  appointmentPerSlot: number
  availableDaysAhead: number
  blockOutDays: number
  earlyThresholdMins: number
  lateThresholdMins: number
  filterMondays: boolean
  filterTuesdays: boolean
  filterWednesdays: boolean
  filterThursdays: boolean
  filterFridays: boolean
  filterSaturdays: boolean
  filterSundays: boolean
  isGlobalSetting: boolean
  serviceGuid: string 
}

export interface AppointmentServiceSettingRequest {
  serviceGuid: string 
  startTimeSG: string
  intervalMins: number | null
  timeslotNumber: number | null
  appointmentPerSlot: number | null
  availableDaysAhead: number | null
  blockOutDays: number | null
  earlyThresholdMins: number | null
  lateThresholdMins: number | null
  filterMondays: boolean | null
  filterTuesdays: boolean | null
  filterWednesdays: boolean | null
  filterThursdays: boolean | null
  filterFridays: boolean | null
  filterSaturdays: boolean | null
  filterSundays: boolean | null
}

export interface AppointmentGlobalSettingRequest {
  startTimeSG: string
  intervalMins: number
  timeslotNumber: number
  appointmentPerSlot: number
  availableDaysAhead: number
  blockOutDays: number
  earlyThresholdMins: number
  lateThresholdMins: number
  filterMondays: boolean
  filterTuesdays: boolean
  filterWednesdays: boolean
  filterThursdays: boolean
  filterFridays: boolean
  filterSaturdays: boolean
  filterSundays: boolean
}


