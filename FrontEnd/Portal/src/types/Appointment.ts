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

